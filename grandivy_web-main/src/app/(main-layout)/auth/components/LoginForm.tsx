"use client";

import { Button } from "@/components/ui/button";
import {
  Form,
  FormControl,
  FormField,
  FormItem,
  FormLabel,
  FormMessage,
} from "@/components/ui/form";
import { Input } from "@/components/ui/input";
import { v4 as uuidv4 } from "uuid";
import { signIn } from "next-auth/react";
import { cn } from "@/lib/utils";
import useStore from "@/store/client/useStore";
import { zodResolver } from "@hookform/resolvers/zod";
import { Eye, EyeOff, Loader } from "lucide-react";
import React, { FC, useState } from "react";
import { useForm } from "react-hook-form";
import { toast } from "sonner";
import { z } from "zod";
import { useFetchIpAddres } from "@/store/server/setting/queries";
import { useRouter } from "next/navigation";
import { usePlayerActivity } from "@/store/server/player/mutation";

const formSchema = z.object({
  username: z.string().min(2).max(50),
  password: z.string().min(6).max(18),
});

interface LoginFormProps {
  setShowForm: (form: string) => void;
}

const LoginForm: FC<LoginFormProps> = ({ setShowForm }) => {
  const [showPassword, setShowPassword] = useState(false);
  const { data: ipAddress } = useFetchIpAddres();
  const playerActivities = usePlayerActivity();
  const [loading, setLoading] = useState(false);
  const { auth, setAuth } = useStore();
  const router = useRouter();

  const form = useForm<z.infer<typeof formSchema>>({
    resolver: zodResolver(formSchema),
    defaultValues: {
      username: "",
      password: "",
    },
  });

  const onSubmit = async (value: z.infer<typeof formSchema>) => {
    setLoading(true);
    let deviceId = auth.deviceId;
    if (!deviceId) {
      deviceId = uuidv4();
    }

    const res = await signIn("credentials", {
      username: value.username,
      password: value.password,
      deviceId,
      ipAddress: ipAddress?.ipAddress,
      location: `${ipAddress?.city},${ipAddress?.region},${ipAddress?.country}`,
      deviceType: navigator.userAgent,
      redirect: false,
      callbackUrl: "/",
    });

    if (!res?.error) {
      toast.success("Successfully login");
      playerActivities.mutate({
        type: "Login",
        ipAddress: ipAddress?.ipAddress ?? "",
      });
      setAuth({ deviceId });

      if (typeof window !== "undefined" && window.ssq) {
        window.ssq.push("setLoginInfo", {
          user_id: value.username,
          user_name: value.username,
          email: `${value.username.toLowerCase().replace(/\s/g, "")}@gmail.com`,
          label_names: ["LoggedInUser"],
          description: "Next.js App User",
        });
      }
      router.refresh();
      router.push("/");
      setLoading(false);
    } else {
      let message = "Login failed! Try again";

      switch (res.error) {
        case "AccessDenied":
          message = res.code as string;
          break;
        case "CredentialsSignin":
          message = res.code as string;
          break;
        default:
          message = res.error;
      }

      toast.error(message);
      setLoading(false);
    }
  };

  return (
    <div>
      <Form {...form}>
        <form onSubmit={form.handleSubmit(onSubmit)} className="space-y-4 mt-6">
          <FormField
            control={form.control}
            name="username"
            render={({ field }) => (
              <FormItem>
                <FormLabel>Username</FormLabel>
                <FormControl>
                  <Input
                    placeholder="Enter user name"
                    {...field}
                    value={field.value}
                    onChange={field.onChange}
                  />
                </FormControl>
                <FormMessage />
              </FormItem>
            )}
          />
          <FormField
            control={form.control}
            name="password"
            render={({ field }) => (
              <FormItem>
                <FormLabel>Password</FormLabel>
                <FormControl>
                  <div className="w-full relative">
                    <Input
                      type={showPassword ? "text" : "password"}
                      placeholder="Enter password"
                      {...field}
                      value={field.value}
                      onChange={field.onChange}
                    />
                    <Button
                      type="button"
                      variant="ghost"
                      className="text-muted-foreground right-0 top-0 absolute"
                      onClick={() => setShowPassword(!showPassword)}
                    >
                      {showPassword ? <Eye /> : <EyeOff />}
                    </Button>
                  </div>
                </FormControl>
                <FormMessage />
              </FormItem>
            )}
          />
          <Button
            disabled={loading}
            variant={"primary"}
            type="submit"
            className="w-full"
          >
            {loading && <Loader className="animate animate-spin" />}
            LOGIN
          </Button>
        </form>
      </Form>
      <div
        className={cn(
          "mt-6 flex items-center justify-center flex-col gap-y-1",
          form.formState.isSubmitting && "pointer-events-none"
        )}
      >
        <p>Don&apos;t you have an account?</p>
        <p
          onClick={() => setShowForm("sign-up")}
          className="text-[#94A34B] cursor-pointer"
        >
          SING UP FOR FREE
        </p>
      </div>
    </div>
  );
};

export default LoginForm;
