import { Button } from "@/components/ui/button";
import {
  Form,
  FormDescription,
  FormField,
  FormItem,
  FormLabel,
  FormMessage,
} from "@/components/ui/form";
import { Input } from "@/components/ui/input";
import { cn } from "@/lib/utils";
import { zodResolver } from "@hookform/resolvers/zod";
import React, { useState } from "react";
import { useForm } from "react-hook-form";
import z from "zod/v3";
import { useFetchPlayer } from "@/store/server/player/queries";
import { useUpdatePlayerWallet } from "@/store/server/player/mutation";
import { toast } from "sonner";

const formSchema = z.object({
  walletAddress: z.string().min(2, {
    message: "Username must be at least 2 characters.",
  }),
});

const WalletSetupForm = () => {
  const [isEdit, setIsEdit] = useState(false);
  const updatePlayerWallet = useUpdatePlayerWallet();
  const { data: userData, isPending: userDataPending } = useFetchPlayer();
  const form = useForm<z.infer<typeof formSchema>>({
    resolver: zodResolver(formSchema),
    defaultValues: {
      walletAddress: userData?.data.Wallet.WalletAddress,
    },
  });

  React.useEffect(() => {
    if (userData?.data.Wallet.WalletAddress) {
      form.reset({ walletAddress: userData.data.Wallet.WalletAddress });
    }
  }, [userData, form]);

  const onSubmit = (values: z.infer<typeof formSchema>) => {
    updatePlayerWallet.mutate(
      {
        walletAddress: values.walletAddress,
        walletId: userData?.data.Wallet.Id ?? "",
      },
      {
        onSuccess: () => {
          setIsEdit(false);
          form.reset({
            walletAddress: values.walletAddress,
          });
          toast.success("Wallet address updated successfully.");
        },
        onError: (error) => {
          toast.error(`Failed to update wallet address: ${error.message}`);
        },
      }
    );
  };
  return (
    <div>
      <h2 className="text-lg">Wallet</h2>
      <Form {...form}>
        <form onSubmit={form.handleSubmit(onSubmit)} className="space-y-4 mt-3">
          <FormField
            control={form.control}
            name="walletAddress"
            render={({ field }) => {
              const maskString = (str: string) => {
                if (!str || str.length <= 6) return str;
                return `${str.slice(0, 3)}${"*".repeat(
                  str.length - 6
                )}${str.slice(-3)}`;
              };

              const maskedValue = isEdit
                ? field.value ?? ""
                : maskString(userData?.data.Wallet.WalletAddress ?? "");

              return (
                <FormItem>
                  <FormLabel>Wallet Address</FormLabel>
                  <Input
                    readOnly={!isEdit}
                    placeholder="Enter wallet address"
                    value={maskedValue}
                    onChange={(e) => field.onChange(e.target.value)}
                    disabled={form.formState.isSubmitting}
                    className={cn(!isEdit && "pointer-events-none")}
                  />
                  {userDataPending && (
                    <FormDescription className="text-red-500">
                      Setup your wallet address
                    </FormDescription>
                  )}
                  <FormMessage />
                </FormItem>
              );
            }}
          />

          {isEdit ? (
            <div className="flex items-center w-full gap-x-3">
              <Button
                disabled={updatePlayerWallet.isPending}
                variant={"secondary"}
                type="button"
                className="w-1/2"
                onClick={() => {
                  setIsEdit(false);
                  form.setValue("walletAddress", "");
                }}
              >
                Cancel
              </Button>
              <Button
                disabled={updatePlayerWallet.isPending}
                variant={"primary"}
                type="submit"
                className="w-1/2"
              >
                Save
              </Button>
            </div>
          ) : (
            <Button
              disabled={form.formState.isSubmitting}
              variant={"primary"}
              type="button"
              className="w-full"
              onClick={() => {
                // const ok = await confirm();
                // if (!ok) return;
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

export default WalletSetupForm;
