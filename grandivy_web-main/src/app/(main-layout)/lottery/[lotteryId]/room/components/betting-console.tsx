"use client";

import { z } from "zod";
import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import {
  Form,
  FormField,
  FormItem,
  FormMessage,
  FormControl,
} from "@/components/ui/form";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { Button } from "@/components/ui/button";
import {
  Sheet,
  SheetContent,
  SheetHeader,
  SheetTitle,
} from "@/components/ui/sheet";
import { RadioGroup, RadioGroupItem } from "@/components/ui/radio-group";
import { cn } from "@/lib/utils";
import {
  useFetchPlayer,
  useFetchPlayerBettingAmount,
} from "@/store/server/player/queries";
import { useState } from "react";
import { useBettingGame } from "@/store/server/games/mutation";
import { toast } from "sonner";
import { Loader } from "lucide-react";

// 1. Zod Schema
const formSchema = z.object({
  amount: z
    .string()
    .refine((val) => !isNaN(Number(val)), {
      message: "Please enter a valid number.",
    })
    .refine((val) => Number(val) > 0, {
      message: "Betting amount must be greater than zero.",
    }),
  playerId: z.string(),
  roundId: z.string(),
  gameTableName: z.string(),
  betRule: z.string(),
  odd: z.number(),
});

type FormValues = z.infer<typeof formSchema>;

interface BettingConsoleProps {
  gameRule: string;
  subRoomId: string;
  gameTableName: string;
  gameOdd: number;
  open: boolean;
  roundId: string;
  minimumAmount: number;
  maximumAmount: number;
  bettingValueRadioGroup: number;
  setOpen: (open: boolean) => void;
  setBettingValueRadioGroup: (amount: number) => void;
  // Rooms?: RoomType[],
  // setRooms: React.Dispatch<React.SetStateAction<RoomType[] | undefined>>;
}

export default function BettingConsole({
  subRoomId,
  gameTableName,
  gameRule,
  open,
  setOpen,
  minimumAmount,
  maximumAmount,
  setBettingValueRadioGroup,
  gameOdd,
  roundId,
  bettingValueRadioGroup,
}: // Rooms,
// setRooms,
BettingConsoleProps) {
  const [amount, setAmount] = useState("");
  const { data: userData, isLoading: userDataLoading } = useFetchPlayer();
  const { data: pendingBetAmount, isLoading: pendingBetAmountLoading } =
    useFetchPlayerBettingAmount();

  const pendingBet = useBettingGame();

  const playerBalance = userData?.data?.Wallet?.Balance ?? 0;
  const playerBettableAmount =
    pendingBetAmount?.data !== undefined
      ? playerBalance - pendingBetAmount.data
      : 0;
  const form = useForm<FormValues>({
    resolver: zodResolver(formSchema),
    defaultValues: {
      amount,
      playerId: "",
      roundId: "",
      gameTableName: "",
      betRule: "",
      odd: 0,
    },
  });

  const bettingAmounts = [10, 50, 100, 200, 500, 1000];

  let updatedBettingAmounts: number[] = [];

  if (minimumAmount === 0) {
    updatedBettingAmounts = [1, 10, 50, 100, 200];
  } else if (minimumAmount === 100) {
    updatedBettingAmounts = [100, 200, 500, 1000, 2000];
  } else if (minimumAmount === 200) {
    updatedBettingAmounts = [200, 500, 1000, 2000, 3000];
  } else if (minimumAmount === 500) {
    updatedBettingAmounts = [500, 1000, 2000, 3000, 5000];
  } else {
    updatedBettingAmounts = bettingAmounts
      .filter((a) => a >= minimumAmount)
      .concat([2000, 3000])
      .slice(0, 5);
  }

  const maxRoomRemaining = maximumAmount;

  const maxAllowedBet = Math.min(playerBettableAmount, maxRoomRemaining);

  //   useEffect(() => {
  //   if (maxAllowedBet <= 0 && !hasShownLimitDialog) {
  //     setShowLimitDialog(true);
  //     setHasShownLimitDialog(true);
  //   }
  // }, [maxAllowedBet, hasShownLimitDialog]);
  const handleRadioChange = (value: number) => {
    setBettingValueRadioGroup(value);
    form.setValue("amount", value.toString());
    setAmount(value.toString());
  };

  const onSubmit = async (data: FormValues) => {
    const value = {
      amount: parseFloat(parseFloat(data.amount).toFixed(2)),
      playerId: userData?.data.Id ?? "",
      roundId: roundId,
      gameTableName,
      betRule: gameRule,
      odd: gameOdd,
    };

    if (value.amount > maxAllowedBet) {
      form.setError("amount", {
        message: "You can't bet over limited amount!",
      });
      return;
    }

    if (value.amount > playerBettableAmount) {
      form.setError("amount", {
        message: "Betting amount exceeds wallet balance.",
      });
      return;
    }

    if (value.amount < minimumAmount) {
      form.setError("amount", {
        message: `Betting amount must be at least ${minimumAmount}`,
      });
      return;
    }
    pendingBet.mutate(
      {
        PlayerId: userData?.data.Id ?? "",
        RoundId: value.roundId,
        GameTableName: value.gameTableName,
        BetRule: value.betRule,
        Amount: parseFloat(value.amount.toFixed(2)),
        Odd: value.odd,
        SubRoomId: subRoomId,
      },
      {
        onSuccess: () => {
          setOpen(false);
          form.reset();
          toast.success("Betting successfully!");
        },
      }
    );
  };

  return (
    <Sheet
      open={open}
      onOpenChange={(e) => {
        setOpen(e);
        setBettingValueRadioGroup(10);
        setAmount("");
        form.reset();
      }}
    >
      <SheetContent side="bottom" className="max-w-lg mx-auto h-[350px]">
        <div className="w-md mx-auto">
          <SheetHeader>
            <SheetTitle className="text-center">
              Click on the amount to bet {`${gameTableName}`}
            </SheetTitle>
          </SheetHeader>

          <div className="my-4 flex flex-col gap-y-6">
            <p className="text-center">
              Your balance amount: ${playerBettableAmount.toFixed(2)}
            </p>

            <RadioGroup
              onValueChange={(e) => handleRadioChange(+e)}
              className="flex items-center justify-center gap-x-2 flex-wrap"
            >
              {updatedBettingAmounts.map((a) => (
                <div key={a} className="flex items-center space-x-2">
                  <RadioGroupItem
                    value={a.toString()}
                    id={a.toString()}
                    className="hidden"
                    disabled={
                      a > maxAllowedBet ||
                      userDataLoading ||
                      pendingBetAmountLoading
                    }
                  />
                  <Label
                    htmlFor={a.toString()}
                    className={cn(
                      "size-10 rounded-full bg-[#ab8030] hover:bg-[#d4f8a9a2] font-bold flex items-center justify-center cursor-pointer",
                      bettingValueRadioGroup === a && "outline",
                      (a > maxAllowedBet ||
                        userDataLoading ||
                        pendingBetAmountLoading) &&
                        "opacity-50 pointer-events-none"
                    )}
                  >
                    {a}
                  </Label>
                </div>
              ))}
            </RadioGroup>

            <Form {...form}>
              <form
                onSubmit={form.handleSubmit(onSubmit)}
                className="space-y-6"
              >
                <FormField
                  control={form.control}
                  name="amount"
                  render={({ field }) => (
                    <FormItem>
                      <FormControl>
                        <Input
                          {...field}
                          inputMode="decimal"
                          onChange={(e) => {
                            const inputValue = e.target.value;
                            if (inputValue === "") {
                              field.onChange("");
                              setAmount("");
                              return;
                            }
                            if (!/^\d+(\.\d{0,2})?$/.test(inputValue)) return;

                            field.onChange(inputValue);
                            setAmount(inputValue);
                          }}
                          placeholder="Enter Betting Amount"
                        />
                      </FormControl>
                      <FormMessage />
                    </FormItem>
                  )}
                />
                {/* <CommonDialog
                  isOpen={isOpenNoEnoughCoinDialog}
                  setIsOpen={setIsOpenNoEnoughCoinDialog}
                  title="Bet Limit!!"
                  description={dialogMessage}
                  isShowFooter={false}
                /> */}

                <Button
                  type="submit"
                  disabled={pendingBet.isPending}
                  className=" w-full  mx-auto text-xl text-black"
                  variant={"primary"}
                >
                  {pendingBet.isPending && (
                    <Loader className=" animate animate-spin" />
                  )}
                  Bet
                </Button>
              </form>
            </Form>
          </div>
        </div>
      </SheetContent>
    </Sheet>
  );
}
