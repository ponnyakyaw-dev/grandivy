import { Button } from "@/components/ui/button";
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogHeader,
  DialogTitle,
  DialogTrigger,
} from "@/components/ui/dialog";
import { ScrollArea } from "@/components/ui/scroll-area";

export default function HowToPlayDialog() {
  return (
    <Dialog>
      <DialogTrigger asChild className=" mb-20">
        <Button className="absolute  z-0" variant={"secondary"} size={"sm"}>
          How to play?
        </Button>
      </DialogTrigger>
      <DialogContent className=" w-md">
        <DialogHeader>
          <DialogTitle>🎯 How to Play on Grandivy</DialogTitle>
          <DialogDescription asChild>
            <ScrollArea className="h-125">
              <div className=" pt-3 bg-white">
                <div className="mb-6">
                  Welcome to Grandivy – your one-stop lottery-style betting
                  platform. Follow this simple guide to start placing your bets
                  and enjoy the thrill!
                </div>
                {/* Step 1 */}
                <div>
                  <h2 className=" font-semibold my-2">
                    1. Choose Your Game Room
                  </h2>
                  <p className="mb-2">
                    Start by selecting one of the available game types:
                  </p>

                  <ul className="list-disc space-y-1 mb-3 pl-4">
                    <li>Happy 10</li>
                    <li>Lucky 28</li>
                    <li>5 of 11</li>
                    <li>5 Mins Lotto</li>
                    <li>PK 10</li>
                    <li>Mark 6</li>
                    <li>Fast 3</li>
                    <li>Global 10 (Coming Soon)</li>
                  </ul>

                  <p>
                    Each game has its own rules and style, but the betting flow
                    remains similar.
                  </p>
                </div>

                {/* Step 2 */}
                <div>
                  <h2 className=" font-semibold my-2">
                    2. Select Your VIP Level
                  </h2>
                  <p className="mb-2">
                    Your VIP level depends on your balance and the minimum bet
                    amount:
                  </p>

                  <div className="overflow-x-auto mb-3">
                    <table className="w-full ">
                      <thead>
                        <tr>
                          <th className=" px-4 py-2 text-left">VIP Level</th>
                          <th className=" px-4 py-2 text-left">Minimum Bet</th>
                          <th className=" px-4 py-2 text-left">
                            Balance Required
                          </th>
                        </tr>
                      </thead>
                      <tbody>
                        <tr>
                          <td className=" px-4 py-2">VIP1</td>
                          <td className=" px-4 py-2">1</td>
                          <td className=" px-4 py-2">0</td>
                        </tr>
                        <tr>
                          <td className=" px-4 py-2">VIP2</td>
                          <td className=" px-4 py-2">100</td>
                          <td className=" px-4 py-2">5,000</td>
                        </tr>
                        <tr>
                          <td className=" px-4 py-2">VIP3</td>
                          <td className=" px-4 py-2">200</td>
                          <td className=" px-4 py-2">10,000</td>
                        </tr>
                        <tr>
                          <td className=" px-4 py-2">TOP VIP</td>
                          <td className=" px-4 py-2">500</td>
                          <td className=" px-4 py-2">30,000</td>
                        </tr>
                      </tbody>
                    </table>
                  </div>

                  <p>
                    Note: You can only access rooms your current balance
                    qualifies for.
                  </p>
                </div>

                {/* Step 3 */}
                <div>
                  <h2 className=" font-semibold my-2">
                    3. Pick Your Betting Section
                  </h2>
                  <p className="mb-2">
                    Each VIP room is divided into sections labeled Ball 1 to
                    Ball 10. In each section, you can place bets on:
                  </p>

                  <ul className="list-disc mb-3 pl-4">
                    <li>ODD or EVEN</li>
                    <li>BIG or SMALL</li>
                  </ul>

                  <p>
                    📌 Odds vary slightly between balls and options (e.g.,
                    2.125, 1.891, etc.), giving you flexible choices.
                  </p>
                </div>

                {/* Step 4 */}
                <div>
                  <h2 className=" font-semibold my-2">4. Place Your Bet</h2>
                  <ul className="list-decimal pl-6 mb-3 space-y-1">
                    <li>Tap on the option you want to bet on.</li>
                    <li>Enter the amount you{"'"}d like to wager.</li>
                    <li>
                      Confirm your bet before the timer runs out for that round.
                    </li>
                  </ul>

                  <p>
                    You{"'"}ll see a countdown timer (e.g., 5:00), so make sure
                    to place your bet before the round closes. Each round lasts
                    6 minutes.
                  </p>
                </div>

                {/* Step 5 */}
                <div>
                  <h2 className=" font-semibold my-2">5. Wait for Results</h2>
                  <p>
                    Once the countdown finishes, the winning results will
                    appear. If your prediction is correct, you{"'"}ll be paid
                    according to the odds shown.
                  </p>
                </div>

                {/* Step 6 */}
                <div>
                  <h2 className=" font-semibold my-2">6. Check Your Balance</h2>
                  <p>
                    Your updated balance will be shown on the top of the screen
                    after each round.
                  </p>
                </div>

                {/* Tips */}
                <div>
                  <h2 className=" font-semibold my-2">
                    🔒 Tips for New Players
                  </h2>
                  <ul className="list-disc pl-6 space-y-1">
                    <li>Start in VIP1 to get familiar.</li>
                    <li>
                      Spread bets across multiple balls to increase chances.
                    </li>
                    <li>Always check the odds before placing your bet.</li>
                    <li>
                      Play responsibly and never bet more than you can afford to
                      lose.
                    </li>
                  </ul>
                </div>
              </div>
            </ScrollArea>
          </DialogDescription>
        </DialogHeader>
      </DialogContent>
    </Dialog>
  );
}
