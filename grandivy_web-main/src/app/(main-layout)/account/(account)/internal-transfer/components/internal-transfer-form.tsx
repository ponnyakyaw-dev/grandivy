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
// import { useTransferPayment } from "@/store/server/player/mutation";
import {
  useFetchPlayer,
  useFetchPlayerBettingAmount,
} from "@/store/server/player/queries";
import { useTransferPayment } from "@/store/server/transactions/mutation";
import { zodResolver } from "@hookform/resolvers/zod";
import { Loader } from "lucide-react";
import { useSession } from "next-auth/react";

import React from "react";
import { useForm } from "react-hook-form";
import { z } from "zod";

const createFormSchema = (playerWithdrawable: number) =>
  z.object({
    amount: z.coerce
      .number()
      .min(10, "Amount is required.")
      .max(300000, "Amount exceeds maximum limit.")
      .max(
        playerWithdrawable,
        "Amount exceeds withdrawable balance."
      ) as z.ZodNumber,
    transferFrom: z.string().optional(),
    transferTo: z.string(),
  });

const InternalTransferForm = () => {
  const [ConfirmDialog, confirm] = useVerifyFundPassword(
    "Verify Fund Password",
    "Verify your fund password to process"
  );
  const { data: userSession } = useSession();
  const { data: userData } = useFetchPlayer();
  const { data: pendingBetAmount } = useFetchPlayerBettingAmount();
  const transferPayment = useTransferPayment();
  const playerWithdrawable = pendingBetAmount
    ? (userData?.data?.Wallet?.Balance as number) - pendingBetAmount?.data
    : 0;
  const formSchema = createFormSchema(playerWithdrawable);

  const form = useForm<z.infer<typeof formSchema>>({
    resolver: zodResolver(formSchema),
    defaultValues: {
      amount: 0,
      transferFrom: "",
      transferTo: "",
    },
  });

  const onSubmit = async (data: z.infer<typeof formSchema>) => {
    const ok = await confirm();
    if (!ok) return;
    transferPayment.mutate(
      {
        ...data,
        transferFrom: userSession?.user.id ?? "",
      },
      {
        onSuccess: () => {
          form.reset();
          transferPayment.reset();
        },
      }
    );
  };
  return (
    <div>
      <ConfirmDialog />
      <Form {...form}>
        <form onSubmit={form.handleSubmit(onSubmit)} className="space-y-4 mt-6">
          <FormField
            control={form.control}
            name="amount"
            render={({ field }) => (
              <FormItem>
                <FormLabel>Amount</FormLabel>
                <Input
                  placeholder="Enter amount to withdraw"
                  {...field}
                  disabled={transferPayment.isPending}
                  type="number"
                  value={field.value ?? "0"}
                  onChange={(e) => {
                    let value = e.target.value;
                    if (value === "") value = "0";
                    value = String(Number(value)); // removes leading zeros
                    field.onChange(value);
                  }}
                />
                <FormMessage />
              </FormItem>
            )}
          />

          <FormField
            control={form.control}
            name="transferTo"
            render={({ field }) => (
              <FormItem>
                <FormLabel>Transfer To</FormLabel>
                <Input
                  disabled={transferPayment.isPending}
                  placeholder="Enter transfer account id"
                  {...field}
                />
                <FormMessage />
              </FormItem>
            )}
          />

          <Button
            variant={"primary"}
            type="submit"
            disabled={transferPayment.isPending}
            className="w-full"
          >
            {transferPayment.isPending && (
              <Loader className=" animate animate-spin" />
            )}
            Transfer
          </Button>
        </form>
      </Form>
    </div>
  );
};

export default InternalTransferForm;
