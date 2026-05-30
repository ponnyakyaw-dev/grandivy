import { Button } from "@/components/ui/button";
import { Checkbox } from "@/components/ui/checkbox";
import {
  Form,
  FormControl,
  FormDescription,
  FormField,
  FormItem,
  FormLabel,
  FormMessage,
} from "@/components/ui/form";
import { Input } from "@/components/ui/input";
import { useRegister } from "@/store/server/auth/mutation";
import { zodResolver } from "@hookform/resolvers/zod";
import { Eye, EyeOff, Loader } from "lucide-react";
import Link from "next/link";
import React, { FC, useState } from "react";
import { useForm } from "react-hook-form";
import { toast } from "sonner";
import z from "zod/v3";

const formSchema = z.object({
  username: z.string().min(2).max(50),
  fundPassword: z.string().min(6).max(18),
  password: z.string().min(6).max(18),
  confirmPassword: z.string().min(6).max(18),
  realName: z.string().min(3).max(50),
  invitationCode: z.string().min(3).max(18),
  isCheck: z.boolean(),
});

interface SignupFormProps {
  setShowForm: (form: string) => void;
}

const SignupForm: FC<SignupFormProps> = ({ setShowForm }) => {
  const [showPassword, setShowPassword] = useState(false);
  const register = useRegister();
  const [showConfirmPassword, setShowConfirmPassword] = useState(false);
  const [showFundPassword, setShowFundPassword] = useState(false);

  const form = useForm<z.infer<typeof formSchema>>({
    resolver: zodResolver(formSchema),
    defaultValues: {
      username: "",
      fundPassword: "",
      password: "",
      confirmPassword: "",
      realName: "",
      invitationCode: "",
      isCheck: false,
    },
  });

  const onSubmit = async (values: z.infer<typeof formSchema>) => {
    if (!values.isCheck) {
      toast.error("Please agree to the User Service Agreement to register.");
      return;
    }
    register.mutate(
      {
        username: values.username.trim(),
        password: values.password,
        name: values.realName,
        invitationCode: values.invitationCode,
        fundPassword: values.fundPassword,
      },
      {
        onSuccess: () => {
          form.reset();
          setShowForm("login");
        },
      }
    );
  };
  return (
    <div className="pb-14">
      <Form {...form}>
        <form onSubmit={form.handleSubmit(onSubmit)} className="space-y-4 mt-6">
          <FormField
            control={form.control}
            name="username"
            render={({ field }) => (
              <FormItem>
                <FormLabel>Username</FormLabel>
                <FormControl>
                  <Input placeholder="Enter user name" {...field} />
                </FormControl>
                <FormDescription>
                  Please enter 2-50 letters, numbers or a combination
                </FormDescription>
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
                <FormDescription>
                  Please enter 60-20 letters, numbers or a combination
                </FormDescription>
                <FormMessage />
              </FormItem>
            )}
          />
          <FormField
            control={form.control}
            name="confirmPassword"
            render={({ field }) => (
              <FormItem>
                <FormLabel>Confirm Password</FormLabel>
                <FormControl>
                  <div className="w-full relative">
                    <Input
                      type={showConfirmPassword ? "text" : "password"}
                      placeholder="Retype password again"
                      {...field}
                    />
                    <Button
                      type="button"
                      variant="ghost"
                      className="text-muted-foreground right-0 top-0 absolute"
                      onClick={() =>
                        setShowConfirmPassword(!showConfirmPassword)
                      }
                    >
                      {showConfirmPassword ? <Eye /> : <EyeOff />}
                    </Button>
                  </div>
                </FormControl>
                <FormDescription>
                  Please enter 6-18 letters, numbers or a combination
                </FormDescription>
                <FormMessage />
              </FormItem>
            )}
          />
          <FormField
            control={form.control}
            name="realName"
            render={({ field }) => (
              <FormItem>
                <FormLabel>Real Name</FormLabel>
                <FormControl>
                  <Input placeholder="Enter real name" {...field} />
                </FormControl>
                <FormDescription>
                  Please enter 3-50 letters, numbers or a combination
                </FormDescription>
                <FormMessage />
              </FormItem>
            )}
          />
          <FormField
            control={form.control}
            name="invitationCode"
            render={({ field }) => (
              <FormItem>
                <FormLabel>Invitation code</FormLabel>
                <FormControl>
                  <Input placeholder="Enter invitation code" {...field} />
                </FormControl>
                <FormDescription>
                  Please enter 3-18 letters, numbers or a combination
                </FormDescription>
                <FormMessage />
              </FormItem>
            )}
          />
          <FormField
            control={form.control}
            name="fundPassword"
            render={({ field }) => (
              <FormItem>
                <FormLabel>Fund Password</FormLabel>
                <FormControl>
                  <div className="w-full relative">
                    <Input
                      type={showFundPassword ? "text" : "password"}
                      placeholder="Enter fund password"
                      {...field}
                    />
                    <Button
                      type="button"
                      variant="ghost"
                      className="text-muted-foreground right-0 top-0 absolute"
                      onClick={() => setShowFundPassword(!showFundPassword)}
                    >
                      {showFundPassword ? <Eye /> : <EyeOff />}
                    </Button>
                  </div>
                </FormControl>
                <FormDescription>
                  Please enter 6-18 letters, numbers or a combination
                </FormDescription>
                <FormMessage />
              </FormItem>
            )}
          />
          <FormField
            control={form.control}
            name="isCheck"
            render={({ field }) => (
              <FormItem className="flex flex-row items-start space-x-3 space-y-0">
                <FormControl>
                  <Checkbox
                    checked={field.value}
                    onCheckedChange={field.onChange}
                  />
                </FormControl>
                <div className="leading-none">
                  <FormLabel>
                    I’m over 18 years old and agree to accept the
                    <br />
                    <Link
                      href={"/user-service-agreement"}
                      className="text-[#94A34B] hover:underline"
                    >
                      User Service Agreement
                    </Link>
                  </FormLabel>
                </div>
              </FormItem>
            )}
          />
          <Button
            disabled={register.isPending}
            variant={"primary"}
            type="submit"
            className="w-full"
          >
            {register.isPending && <Loader className="animate animate-spin" />}
            SIGN UP
          </Button>
        </form>
      </Form>
    </div>
  );
};

export default SignupForm;
