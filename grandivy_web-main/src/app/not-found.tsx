import Link from "next/link";
import { Button } from "@/components/ui/button";
import { HomeIcon } from "lucide-react";
import defaultLogo from "@/assets/img/logo.png";
import Image from "next/image";
import ContentLayout from "@/Layout/content-layout";

export default function NotFoundPage() {
  return (
    <ContentLayout>
      <div className="flex flex-col items-center justify-center h-screen space-y-6">
        <div className="flex items-center space-x-3">
          <Image src={defaultLogo} alt="Logo" width={150} height={150} />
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
    </ContentLayout>
  );
}
