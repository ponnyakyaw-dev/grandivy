import { Button } from "@/components/ui/button";
import {
  Form,
  FormField,
  FormItem,
  FormLabel,
  FormMessage,
} from "@/components/ui/form";
import { Input } from "@/components/ui/input";
import useVerifyFundPassword from "@/hooks/use-verify-fund-password";
import { cn } from "@/lib/utils";
import { useUpdatePlayer } from "@/store/server/player/mutation";
import { zodResolver } from "@hookform/resolvers/zod";
import { Loader } from "lucide-react";
import React, { useState } from "react";
import { useForm } from "react-hook-form";
import { toast } from "sonner";
import z from "zod/v3";

const FormSchema = z.object({
  paymentPassword: z.string(),
});

const PaymentPasswordForm = () => {
  const [isEdit, setIsEdit] = useState(false);
  const [ConfirmDialog, confirm] = useVerifyFundPassword(
    "Verify Fund Password",
    "Verify your fund password to process"
  );
  const paymentPasssword = useUpdatePlayer();
  const form = useForm<z.infer<typeof FormSchema>>({
    resolver: zodResolver(FormSchema),
    defaultValues: {
      paymentPassword: "",
    },
  });

  const onSubmit = async (values: z.infer<typeof FormSchema>) => {
    const ok = await confirm();
    if (!ok) return;
    paymentPasssword.mutate(
      {
        FundPassword: values.paymentPassword,
      },
      {
        onSuccess: () => {
          toast.success("Payment update successfully!");
          form.reset();
          setIsEdit(false);
        },
        onError: (error) => {
          toast.error(`Failed to update payment password: ${error.message}`);
        },
      }
    );
  };
  return (
    <div>
      <h2 className="text-lg my-3">Payment password</h2>
      <ConfirmDialog />
      <Form {...form}>
        <form onSubmit={form.handleSubmit(onSubmit)} className="space-y-4 mt-3">
          <FormField
            control={form.control}
            name="paymentPassword"
            render={({ field }) => (
              <FormItem>
                <FormLabel>Payment Password</FormLabel>
                <Input
                  readOnly={!isEdit}
                  type="password"
                  className={cn(!isEdit && "pointer-events-none")}
                  placeholder="Enter password"
                  {...field}
                />
                <FormMessage />
              </FormItem>
            )}
          />

          {isEdit ? (
            <div className="flex items-center w-full gap-x-3">
              <Button
                disabled={paymentPasssword.isPending}
                variant="secondary"
                type="button"
                className=" w-1/2 rounded-full"
                onClick={() => {
                  setIsEdit(false);
                  form.setValue("paymentPassword", "");
                }}
              >
                Cancel
              </Button>
              <Button
                disabled={paymentPasssword.isPending}
                variant="primary"
                className=" w-1/2"
                type="submit"
              >
                {paymentPasssword.isPending && (
                  <Loader className=" animate animate-spin" />
                )}
                Save
              </Button>
            </div>
          ) : (
            <Button
              variant={"primary"}
              type="button"
              className="w-full"
              onClick={() => {
                setIsEdit(true);
              }}
            >
              Edit
            </Button>
          )}
        </form>
      </Form>
    </div>
  );
};

export default PaymentPasswordForm;
