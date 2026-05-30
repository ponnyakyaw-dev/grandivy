"use client";

import { Card, CardContent, CardFooter } from "@/components/ui/card";
import { z } from "zod";
import { zodResolver } from "@hookform/resolvers/zod";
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
import { useForm } from "react-hook-form";
import { useEffect, useRef, useState } from "react";
import Image from "next/image";
import { Avatar, AvatarFallback } from "@/components/ui/avatar";
import { ImageIcon, Loader } from "lucide-react";
import { Dialog, DialogContent, DialogTitle } from "@/components/ui/dialog";
import useVerifyFundPassword from "@/hooks/use-verify-fund-password";
import DepositReminder from "./deposit-reminder";
import { ScrollArea } from "@/components/ui/scroll-area";
import { useDepositPayment } from "@/store/server/transactions/mutation";

interface DepositCreateFormDialogProps {
  method: string;
  isOpen: boolean;
  setIsOpen: (isOpen: boolean) => void;
}

export default function DepositCreateFormDialog({
  method,
  isOpen,
  setIsOpen,
}: DepositCreateFormDialogProps) {
  const [ConfirmDialog, confirm] = useVerifyFundPassword(
    "Verify Fund Password",
    "Please enter your fund password to continue."
  );

  const [isLoading, setIsLoading] = useState(false);
  const [isUploading, setIsUploading] = useState(false);
  const fileInputRef = useRef<HTMLInputElement>(null);

  const depositPayment = useDepositPayment();

  const formSchema = z.object({
    amount: z.coerce
      .number()
      .min(100, "Amount at least 100 required.") as z.ZodNumber,
    paymentMethod: z.string(),
    paymentAddress: z.string().min(1, "Payment address is required."),
    evident: z
      .union([
        z.instanceof(File),
        z.string().transform((v) => (v === "" ? undefined : v)),
      ])
      .optional(),
  });

  const form = useForm<z.infer<typeof formSchema>>({
    resolver: zodResolver(formSchema),
    defaultValues: {
      amount: 0,
      evident: "",
      paymentAddress: "",
      paymentMethod: method,
    },
  });

  async function onSubmit() {
    const values = form.getValues();

    const ok = await confirm();
    if (!ok) return;

    setIsLoading(true);

    const finalValue = {
      Amount: +values.amount,
      PaymentAddress: values.paymentAddress,
      PaymentMethod: values.paymentMethod,
      ImageUrl: values.evident ?? "",
    };

    depositPayment.mutate(finalValue, {
      onSuccess: () => {
        form.reset();
        setIsOpen(false);
        setIsLoading(false);
      },
      onError: () => setIsLoading(false),
    });
  }

  const handleImageChange = async (e: React.ChangeEvent<HTMLInputElement>) => {
    const file = e.target.files?.[0];
    if (!file) return;

    if (
      !["image/jpeg", "image/png", "image/jpg", "image/svg+xml"].includes(
        file.type
      )
    ) {
      alert("Invalid file type. Only JPG, PNG, and SVG are allowed.");
      return;
    }

    setIsUploading(true);

    try {
      const formData = new FormData();
      formData.append("file", file);

      const response = await fetch("/api/s3-upload", {
        method: "POST",
        body: formData,
      });

      if (!response.ok) throw new Error("Upload failed");

      const { url } = await response.json();
      form.setValue("evident", url);
    } catch {
      alert("Failed to upload image. Please try again.");
    } finally {
      setIsUploading(false);
    }
  };

  useEffect(() => {
    if (method) {
      form.setValue("paymentMethod", method);
    }
  }, [method, form]);

  return (
    <>
      <ConfirmDialog />
      <Dialog
        open={isOpen}
        onOpenChange={(e) => {
          setIsOpen(e);
          if (!e) form.reset();
        }}
      >
        <DialogContent className="!max-w-md">
          <DialogTitle className="text-center font-bold">
            Create Deposit
          </DialogTitle>

          <ScrollArea className="max-h-[500px]">
            <Card className="border-none">
              <CardContent>
                <Form {...form}>
                  <form
                    onSubmit={form.handleSubmit(onSubmit)}
                    className="space-y-6"
                  >
                    <FormField
                      control={form.control}
                      name="paymentMethod"
                      render={({ field }) => (
                        <FormItem>
                          <FormControl>
                            <Input type="hidden" {...field} />
                          </FormControl>
                        </FormItem>
                      )}
                    />

                    <FormField
                      control={form.control}
                      name="amount"
                      render={({ field }) => (
                        <FormItem>
                          <FormLabel>Deposit Amount</FormLabel>
                          <FormControl>
                            <Input
                              type="number"
                              placeholder="Enter deposit amount"
                              {...field}
                            />
                          </FormControl>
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
                          <FormControl>
                            <Input
                              placeholder="Enter payment address"
                              {...field}
                            />
                          </FormControl>
                          <FormMessage />
                        </FormItem>
                      )}
                    />

                    <FormField
                      control={form.control}
                      name="evident"
                      render={({ field }) => (
                        <div className="flex items-center gap-4">
                          {field.value ? (
                            <div className="relative size-20 rounded-full">
                              <Image
                                alt="Payment slip"
                                src={field.value as string}
                                unoptimized
                                fill
                                className="object-cover rounded-full"
                              />
                            </div>
                          ) : (
                            <Avatar className="size-20">
                              <AvatarFallback>
                                <ImageIcon className="size-10 text-neutral-500" />
                              </AvatarFallback>
                            </Avatar>
                          )}

                          <div>
                            <p className="font-semibold">Deposit Slip</p>
                            <p className="text-sm text-muted-foreground">
                              JPG, PNG, or SVG (up to 2MB)
                            </p>

                            <input
                              ref={fileInputRef}
                              type="file"
                              className="hidden"
                              accept="image/jpeg,image/png,image/jpg,image/svg+xml"
                              onChange={handleImageChange}
                            />

                            <Button
                              disabled={isLoading || isUploading}
                              variant="secondary"
                              type="button"
                              size="sm"
                              className="mt-2"
                              onClick={() => fileInputRef.current?.click()}
                            >
                              {isUploading && (
                                <Loader className="mr-2 h-4 w-4 animate-spin" />
                              )}
                              {isUploading ? "Uploading..." : "Upload Image"}
                            </Button>
                          </div>
                        </div>
                      )}
                    />

                    <div className="flex items-center gap-3">
                      <Button
                        disabled={isLoading}
                        type="submit"
                        className="font-bold"
                      >
                        {isLoading && (
                          <Loader className="mr-2 h-4 w-4 animate-spin" />
                        )}
                        Create Deposit
                      </Button>
                    </div>
                  </form>
                </Form>
              </CardContent>

              <CardFooter>
                <DepositReminder />
              </CardFooter>
            </Card>
          </ScrollArea>
        </DialogContent>
      </Dialog>
    </>
  );
}
