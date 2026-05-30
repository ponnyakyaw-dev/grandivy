import Link from "next/link";
import { Button } from "@/components/ui/button";
import { HomeIcon } from "lucide-react";
import Image from "next/image";
import defaultLogo from "@/assets/img/logo.png";

export default function NotFoundPage() {
  return (
    <>
      {/* <div className="space-y-3 flex flex-col items-center justify-center h-screen">
        <h1 className="text-4xl font-bold tracking-tighter">404</h1>
        <h2 className="text-2xl font-semibold tracking-tight">
          Page Not Found
        </h2>
        <p className="text-muted-foreground text-sm">
          Oops! The page you&apos;re looking for doesn&apos;t exist or has been
          moved.
        </p>
        <Button variant="primary" asChild className="mt-4">
          <Link href="/" className="inline-flex items-center">
            <HomeIcon className="mr-2 h-4 w-4" />
            Back to Home
          </Link>
        </Button>
      </div> */}

      <div className="flex flex-col items-center justify-center h-screen space-y-6">
        <div className="flex items-center space-x-3">
          <Image src={defaultLogo} alt="Logo" width={150} height={150} />
          {/* <h1 className="text-3xl font-bold tracking-tight"></h1> */}
        </div>

        {/* Coming Soon text */}
        <p className="text-2xl font-semibold text-center text-black/70">
          This page will coming soon!
        </p>

        {/* Back to Home */}
        <Button variant="primary" asChild className="mt-4">
          <Link href="/" className="inline-flex items-center">
            <HomeIcon className="mr-2 h-4 w-4" />
            Back to Home
          </Link>
        </Button>
      </div>
    </>
  );
}
