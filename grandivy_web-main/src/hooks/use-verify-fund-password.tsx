"use client";

import { Button } from "@/components/ui/button";
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from "@/components/ui/dialog";
import { Input } from "@/components/ui/input";
import { Eye, EyeOff } from "lucide-react";
import { FormEvent, useState, type JSX } from "react";
import { toast } from "sonner";

export default function useVerifyFundPassword(
  title: string,
  message: string
): [() => JSX.Element, () => Promise<boolean>] {
  const [promise, setPromise] = useState<{
    resolve: (value: boolean) => void;
  } | null>(null);

  const confirm = () =>
    // eslint-disable-next-line @typescript-eslint/no-unused-vars
    new Promise((resolve: (value: boolean) => void, reject) => {
      setPromise({ resolve });
    });

  const handleClose = () => {
    setPromise(null);
  };

  const handleCancel = () => {
    promise?.resolve(false);
    handleClose();
  };

  const handleConfirm = async (e: FormEvent<HTMLFormElement>) => {
    e.preventDefault();

    const formData = new FormData(e.currentTarget);
    const fundPassword = formData.get("fundPassword") as string;

    try {
      const res = await fetch("/api/player", {
        method: "GET",
        headers: {
          "Content-Type": "application/json",
        },
      });

      if (!res.ok) {
        toast.error("Error when checking fund password");
        promise?.resolve(false);
        return;
      }

      const resData = await res.json();
      if (resData.data.FundPassword !== fundPassword) {
        toast.error("Invalid fund password");
        promise?.resolve(false);
        return;
      }

      promise?.resolve(true);
      handleClose();
    } catch {
      toast.error("Error when checking fund password");
      promise?.resolve(false);
    }
  };

  const ConfirmDialog = () => {
    const [showFundPassword, setShowFundPassword] = useState(false);

    return (
      <Dialog open={promise !== null}>
        <DialogContent className=" !max-w-md">
          <DialogHeader>
            <DialogTitle>{title}</DialogTitle>
            <DialogDescription>{message}</DialogDescription>
          </DialogHeader>
          <form onSubmit={handleConfirm}>
            <div className="w-full relative">
              <Input
                type={showFundPassword ? "text" : "password"}
                name="fundPassword"
                placeholder="Enter your fund password"
              />
              <Button
                type="button"
                variant="ghost"
                className="text-muted-foreground right-0 top-0 absolute"
                onClick={() => setShowFundPassword((prev) => !prev)}
              >
                {showFundPassword ? <Eye /> : <EyeOff />}
              </Button>
            </div>
            <DialogFooter className="mt-2 flex items-center gap-x-6">
              <Button type="button" onClick={handleCancel} variant={"outline"}>
                Cancel
              </Button>
              <Button type="submit">Confirm</Button>
            </DialogFooter>
          </form>
        </DialogContent>
      </Dialog>
    );
  };

  return [ConfirmDialog, confirm];
}
