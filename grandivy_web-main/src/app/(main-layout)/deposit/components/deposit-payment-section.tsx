import { Input } from "@/components/ui/input";
import { cn } from "@/lib/utils";
import { Copy, CopyCheck } from "lucide-react";
import Image from "next/image";
import React, { useState } from "react";

interface DepositPaymentSectionProps {
  paymentAddressValue: string;
  paymentMethod: "TRC 20" | "ERC 20";
  TRCWalletAddress: string;
  ERCWalletAddress: string;
  setPaymentMethod: React.Dispatch<React.SetStateAction<"TRC 20" | "ERC 20">>;
  setPaymentAddressValue: (paymentAddressValue: string) => void;
}

export default function DepositPaymentSection({
  paymentMethod,
  paymentAddressValue,
  TRCWalletAddress,
  ERCWalletAddress,
  setPaymentAddressValue,
  setPaymentMethod,
}: DepositPaymentSectionProps) {
  const [isCopied, setIsCopied] = useState(false);

  const handleCopy = () => {
    window.navigator.clipboard.writeText(paymentAddressValue).then(() => {
      setIsCopied(true);
    });
    setTimeout(() => {
      setIsCopied(false);
    }, 1000);
  };
  return (
    <div className="mt-6">
      <h2 className="text-xl font-bold">Payment method</h2>
      <p>Please select a blockchain</p>
      <div className="flex items-center justify-center gap-x-2 mt-4">
        <div
          onClick={() => {
            setPaymentMethod("TRC 20");
            setPaymentAddressValue(TRCWalletAddress);
          }}
          className={cn(
            "w-full flex items-center justify-center flex-col border rounded-md p-4 bg-neutral-200 cursor-pointer",
            paymentMethod === "TRC 20" && "border-[#94A34B] bg-[#FAFDEB]"
          )}
        >
          <Image
            src={"/assets/img/trc_20_icon.png"}
            alt="trc 20"
            width={40}
            height={40}
          />
          <span className="mt-2 font-bold text-base">TRC 20</span>
        </div>
        <div
          onClick={() => {
            setPaymentMethod("ERC 20");
            setPaymentAddressValue(ERCWalletAddress);
          }}
          className={cn(
            "w-full flex items-center justify-center flex-col border rounded-md p-4 bg-neutral-200 cursor-pointer",
            paymentMethod === "ERC 20" && "border-[#94A34B] bg-[#FAFDEB]"
          )}
        >
          <Image
            src="/assets/img/erc_20_icon.png"
            // src={"/img/erc_20_icon.png"}
            alt="erc 20"
            width={27}
            height={30}
          />
          <span className="mt-2 font-bold text-base">ERC 20</span>
        </div>
      </div>
      <div className="mt-4 relative w-full">
        <Input
          readOnly
          value={paymentAddressValue}
          placeholder="PaymentAddress"
          className="w-full pr-10 pointer-events-none"
        />
        {isCopied ? (
          <CopyCheck className="pointer-events-none text-muted-foreground absolute top-2 right-2 cursor-pointer" />
        ) : (
          <Copy
            onClick={handleCopy}
            className="text-muted-foreground absolute top-2 right-2 cursor-pointer"
          />
        )}
      </div>
    </div>
  );
}
