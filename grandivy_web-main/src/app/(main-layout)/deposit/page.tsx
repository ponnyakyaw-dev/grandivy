"use client";

import { CustomBreadcrumb } from "@/components/custom-breadcrumb";
import { Button } from "@/components/ui/button";
// import ContentLayout from "@/Layout/content-layout";
import { ChevronLeft } from "lucide-react";
import { useRouter } from "next/navigation";
import React, { useEffect, useState } from "react";
import { useFetchSiteSetting } from "@/store/server/setting/queries";
import { QRCodeSVG } from "qrcode.react";
import { useSession } from "next-auth/react";
import { CommonDialog } from "@/components/common-dialog";
import Image from "next/image";
import dynamic from "next/dynamic";

const DepositCreateFormDialog = dynamic(
  () => import("./components/deposit-create-form-dialog"),
  { ssr: false }
);

const DepositPaymentSection = dynamic(
  () => import("./components/deposit-payment-section"),
  { ssr: false }
);

const DepositPage = () => {
  const router = useRouter();
  const [isOpen, setIsOpen] = useState(false);
  const { status } = useSession();
  const [isOpenUnauthorizedDialog, setIsOpenUnauthorizedDialog] =
    useState(false);
  const [paymentAddressValue, setPaymentAddressValue] = useState("");
  const [paymentMethod, setPaymentMethod] = useState<"TRC 20" | "ERC 20">(
    "TRC 20"
  );

  const { data: siteSetting } = useFetchSiteSetting();

  useEffect(() => {
    if (siteSetting) {
      setPaymentAddressValue(siteSetting?.TrcwalletAddress);
    }
  }, [siteSetting]);

  useEffect(() => {
    setIsOpenUnauthorizedDialog(status === "unauthenticated");
  }, [status]);
  return (
    <>
      <div className="p-4 pb-20 ">
        <CustomBreadcrumb />

        <Button
          className="flex items-center gap-2"
          variant={"ghost"}
          onClick={() => router.back()}
        >
          <ChevronLeft />
          <span className="text-base">Deposit</span>
        </Button>

        {/* QR Code */}
        <DepositPaymentSection
          paymentMethod={paymentMethod}
          setPaymentMethod={setPaymentMethod}
          setPaymentAddressValue={setPaymentAddressValue}
          paymentAddressValue={paymentAddressValue}
          TRCWalletAddress={siteSetting?.TrcwalletAddress ?? ""}
          ERCWalletAddress={siteSetting?.ErcwalletAddress ?? ""}
        />
        {paymentMethod === "TRC 20" ? (
          siteSetting?.TrcqrCode ? (
            <div className="w-full h-[270px] relative my-8">
              <Image
                src={siteSetting?.TrcqrCode}
                alt="walletAddress QR Code image"
                fill
              />
            </div>
          ) : (
            <div className="flex-1 flex items-center justify-center my-14">
              <QRCodeSVG value={siteSetting?.TrcwalletAddress ?? ""} />
            </div>
          )
        ) : siteSetting?.ErcqrCode ? (
          <div className="w-full h-[270px] relative my-8">
            <Image
              src={siteSetting?.ErcqrCode}
              alt="walletAddress QR Code image"
              fill
            />
          </div>
        ) : (
          <div className="flex-1 flex items-center justify-center my-14">
            <QRCodeSVG value={siteSetting?.ErcwalletAddress ?? ""} />
          </div>
        )}

        <div className="flex w-full items-center gap-x-2">
          <Button
            size={"lg"}
            variant="secondary"
            className=" w-1/2 font-bold"
            onClick={() => router.back()}
          >
            BACK
          </Button>
          <Button
            size={"lg"}
            variant={"primary"}
            className=" w-1/2 font-bold"
            onClick={() => {
              setIsOpen(true);
            }}
          >
            CONTINUE
          </Button>
        </div>
      </div>
      <CommonDialog
        isOpen={isOpenUnauthorizedDialog}
        setIsOpen={setIsOpenUnauthorizedDialog}
        isShowFooter={true}
      />
      <DepositCreateFormDialog
        isOpen={isOpen}
        setIsOpen={setIsOpen}
        method={paymentMethod}
      />
    </>
  );
};

export default DepositPage;
