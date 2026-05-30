import { Alert, AlertDescription, AlertTitle } from "@/components/ui/alert";
import { Button } from "@/components/ui/button";
import { Loader } from "lucide-react";

export default function ShowGameFinishAlert() {
  return (
    <Alert className="mt-4">
      <AlertTitle className="flex items-center gap-x-2">
        {/* <Icon className=" animate animate-spin size-4" /> Preparing new
        game... */}
        <Loader className="mr-3 size-5 animate-spin ..." />
        Preparing new game...
      </AlertTitle>
      <AlertDescription>
        <p className="text-muted-foreground">
          If new game not start immediately, Please refresh the page to clear
          the cache.
        </p>
        <div className="mt-2 flex justify-end">
          <Button
            onClick={() => {
              window.location.reload();
            }}
            size={"sm"}
          >
            Refresh
          </Button>
        </div>
      </AlertDescription>
    </Alert>
  );
}
