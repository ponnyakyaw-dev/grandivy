"use client";

import React from "react";
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogHeader,
  DialogTitle,
  DialogFooter,
} from "@/components/ui/dialog";
import { Button } from "@/components/ui/button";
import { AlertCircle } from "lucide-react";
import Link from "next/link";
import { cn } from "@/lib/utils";

interface CommonDialogProps {
  isOpen: boolean;
  title?: string;
  description?: string;
  isShowFooter?: boolean;
  setIsOpen?: (isOpen: boolean) => void;
}

export function CommonDialog({
  isOpen,
  title = "Unauthorized Action",
  description = "You are not authorized to perform this action. Please log in or contact an administrator for assistance.",
  isShowFooter,
  setIsOpen,
}: CommonDialogProps) {
  return (
    <Dialog open={isOpen} onOpenChange={setIsOpen}>
      <DialogContent className=" w-md">
        <DialogHeader>
          <DialogTitle className="flex items-center gap-2 text-destructive">
            <AlertCircle className="h-5 w-5" />
            {title}
          </DialogTitle>
          <DialogDescription>{description}</DialogDescription>
        </DialogHeader>
        <DialogFooter
          className={cn("gap-3", isShowFooter ? "block" : "hidden")}
        >
          <Button className="w-full sm:w-auto mr-2" asChild>
            <Link href={"/"}>Back to Home</Link>
          </Button>
          <Button className="w-full sm:w-auto" asChild>
            <Link href={"/auth"}>Login</Link>
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  );
}
