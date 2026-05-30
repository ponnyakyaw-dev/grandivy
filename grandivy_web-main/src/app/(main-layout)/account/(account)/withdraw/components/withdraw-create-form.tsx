"use client";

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
import {
  useFetchPlayer,
  useFetchPlayerBettingAmount,
} from "@/store/server/player/queries";
import { useWithdrawPayment } from "@/store/server/transactions/mutation";
import { zodResolver } from "@hookform/resolvers/zod";
import { Loader } from "lucide-react";
import { useForm } from "react-hook-form";
import { toast } from "sonner";
import { z } from "zod";

const formSchema = z.object({
  amount: z.coerce.number().min(20, "Amount is required.") as z.ZodNumber,
  paymentMethod: z.string().min(1, "Payment method is required."),
  paymentAddress: z.string(),
});

export default function WithdrawCreateForm() {
  const { data: userData, isLoading: userDataLoading } = useFetchPlayer();
  const withdrawPayment = useWithdrawPayment();
  const maskString = (str: string) => {
    if (!str || str.length <= 6) return str;
    return `${str.slice(0, 3)}${"*".repeat(str.length - 6)}${str.slice(-3)}`;
  };
  const maskedValue =
    userData?.data?.Wallet?.WalletAddress &&
    maskString(userData?.data?.Wallet?.WalletAddress);

  const form = useForm<z.infer<typeof formSchema>>({
    resolver: zodResolver(formSchema),
    defaultValues: {
      amount: 0,
      paymentAddress: userData?.data.Wallet.WalletAddress ?? "",
      paymentMethod: "",
    },
  });

  const { data: pendingBetAmount, isLoading: pendingBetAmountLoading } =
    useFetchPlayerBettingAmount();

  const playerWithdrawable = pendingBetAmount
    ? (userData?.data?.Wallet?.Balance as number) - pendingBetAmount?.data
    : 0;

  const [ConfirmDialog, confirm] = useVerifyFundPassword(
    "Verify Fund Password",
    "Verify your fund password to process"
  );

  async function onSubmit(values: z.infer<typeof formSchema>) {
    const ok = await confirm();
    if (!ok) return;

    if (values.amount > playerWithdrawable) {
      toast.error("Amount exceeds withdrawable balance.");
      return;
    }

    withdrawPayment.mutate(
      {
        Amount: values.amount,
        PaymentMethod: values.paymentMethod,
        PaymentAddress: values.paymentAddress,
      },
      {
        onSuccess: () => {
          form.reset();
        },
      }
    );
  }

  return (
    <>
      <ConfirmDialog />
      <div>
        <Form {...form}>
          <form
            onSubmit={form.handleSubmit(onSubmit)}
            className="space-y-4 mt-6"
          >
            <FormField
              control={form.control}
              name="amount"
              render={({ field }) => (
                <FormItem>
                  <FormLabel>Amount</FormLabel>
                  <Input
                    type="number"
                    placeholder="Enter amount to withdraw"
                    {...field}
                  />
                  <FormMessage />
                </FormItem>
              )}
            />

            <div className="bg-slate-50 p-4 rounded-md shadow-sm flex justify-between items-center mt-4">
              {/* Left side: amount info */}
              <div>
                <p className="text-sm text-gray-600">Estimated amount 0 USDT</p>
                <p className="text-sm text-gray-600">Handling fee 0 USDT</p>
                <p className="text-sm text-red-500">
                  3% of the withdrawal amount
                </p>
              </div>

              {/* Right side: bold message and icon */}
              <div className="flex items-center gap-2">
                {/* Example icon placeholder */}
                <svg
                  className="w-6 h-6 text-red-500"
                  fill="currentColor"
                  viewBox="0 0 24 24"
                >
                  <path d="M12 2a10 10 0 100 20 10 10 0 000-20zm1 15h-2v-2h2v2zm0-4h-2V7h2v6z" />
                </svg>
              </div>
            </div>

            <FormField
              control={form.control}
              name="paymentMethod"
              render={({ field }) => (
                <FormItem>
                  <FormLabel>Payment Method</FormLabel>
                  <Input
                    placeholder="Enter payment method"
                    {...field}
                    disabled={
                      form.formState.isSubmitting ||
                      userDataLoading ||
                      pendingBetAmountLoading
                    }
                  />
                  <FormMessage />
                </FormItem>
              )}
            />
            <FormField
              control={form.control}
              name="paymentAddress"
              render={({ field }) => (
                <FormItem>
                  <FormLabel>Payment Address</FormLabel>
                  <Input
                    placeholder="Enter payment address"
                    readOnly
                    className=" pointer-events-none"
                    value={maskedValue}
                    onChange={field.onChange}
                  />
                  <FormMessage />
                </FormItem>
              )}
            />

            <Button
              variant={"primary"}
              type="submit"
              className="w-full"
              disabled={withdrawPayment.isPending}
            >
              {withdrawPayment.isPending && (
                <Loader className=" animate animate-spin" />
              )}
              WITHDRAW
            </Button>
          </form>
        </Form>
      </div>
    </>
  );
}
