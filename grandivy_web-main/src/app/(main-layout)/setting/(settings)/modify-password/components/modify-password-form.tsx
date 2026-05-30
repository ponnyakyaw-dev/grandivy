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
import { cn } from "@/lib/utils";
import { useModifyPassword } from "@/store/server/player/mutation";
import { zodResolver } from "@hookform/resolvers/zod";
import { Eye, EyeOff } from "lucide-react";
import React, { useState } from "react";
import { useSession } from "next-auth/react";
import { useForm } from "react-hook-form";
import z from "zod/v3";
import { toast } from "sonner";

const formSchema = z
  .object({
    oldPassword: z
      .string()
      .min(6, "Old password must be at least 6 characters"),
    newPassword: z
      .string()
      .min(6, "New password must be at least 6 characters"),
    confirmPassword: z
      .string()
      .min(6, "Confirm password must be at least 6 characters"),
  })
  .refine((data) => data.newPassword === data.confirmPassword, {
    message: "Passwords do not match",
    path: ["confirmPassword"],
  });

const ModifyPasswordForm = () => {
  const [showOldPassword, setShowOldPassword] = useState(false);
  const [showNewPassword, setShowNewPassword] = useState(false);
  const [showConfirmPassword, setShowConfirmPassword] = useState(false);
  const [isEdit, setIsEdit] = useState(false);
  const modifyPassword = useModifyPassword();
  const session = useSession();

  const form = useForm<z.infer<typeof formSchema>>({
    resolver: zodResolver(formSchema),
    defaultValues: {
      oldPassword: "",
      newPassword: "",
      confirmPassword: "",
    },
  });

  async function onSubmit(values: z.infer<typeof formSchema>) {
    modifyPassword.mutate(
      {
        playerId: session.data?.user?.id || "",
        oldPassword: values.oldPassword,
        newPassword: values.newPassword,
        confirmPassword: values.confirmPassword,
      },
      {
        onSuccess: () => {
          setIsEdit(false);
          form.reset();
        },
        onError: (error) => {
          console.error("Error modifying password:", error);
          toast.error(`Failed to modify password: ${error.message}`);
        },
      }
    );
  }

  const renderPasswordField = (
    name: "oldPassword" | "newPassword" | "confirmPassword",
    label: string,
    show: boolean,
    toggleShow: () => void
  ) => (
    <FormField
      control={form.control}
      name={name}
      render={({ field }) => (
        <FormItem>
          <FormLabel>{label}</FormLabel>
          <FormControl>
            <div className="w-full relative">
              <Input
                {...field}
                type={show ? "text" : "password"}
                placeholder={`Enter ${label.toLowerCase()}`}
                readOnly={!isEdit}
                disabled={form.formState.isSubmitting}
                className={cn(!isEdit && "pointer-events-none")}
              />
              <Button
                type="button"
                variant="ghost"
                className="text-muted-foreground absolute right-0 top-0"
                onClick={toggleShow}
              >
                {show ? <Eye /> : <EyeOff />}
              </Button>
            </div>
          </FormControl>
          <FormMessage />
        </FormItem>
      )}
    />
  );
  return (
    <div>
      <h2 className="text-lg my-3">Modify Password</h2>
      <Form {...form}>
        <form onSubmit={form.handleSubmit(onSubmit)} className="space-y-4 mt-3">
          {renderPasswordField(
            "oldPassword",
            "Old Password",
            showOldPassword,
            () => setShowOldPassword((prev) => !prev)
          )}
          {renderPasswordField(
            "newPassword",
            "New Password",
            showNewPassword,
            () => setShowNewPassword((prev) => !prev)
          )}
          {renderPasswordField(
            "confirmPassword",
            "Confirm Password",
            showConfirmPassword,
            () => setShowConfirmPassword((prev) => !prev)
          )}

          {isEdit ? (
            <div className="flex items-center w-full  gap-x-3">
              <Button
                type="button"
                variant="secondary"
                className=" w-1/2 rounded-full"
                disabled={form.formState.isSubmitting}
                onClick={() => {
                  setIsEdit(false);
                  form.reset();
                }}
              >
                Cancel
              </Button>
              <Button
                type="submit"
                variant="primary"
                className="w-1/2 "
                disabled={form.formState.isSubmitting}
              >
                Save
              </Button>
            </div>
          ) : (
            <Button
              type="button"
              variant="primary"
              className="w-full"
              disabled={form.formState.isSubmitting}
              onClick={() => setIsEdit(true)}
            >
              Edit
            </Button>
          )}
        </form>
      </Form>
    </div>
  );
};

export default ModifyPasswordForm;
