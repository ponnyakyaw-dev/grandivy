"use client";

import { Card, CardContent } from "@/components/ui/card";
import { Tabs, TabsContent, TabsList, TabsTrigger } from "@/components/ui/tabs";
import { cn } from "@/lib/utils";
import Image from "next/image";
import React, { useState } from "react";
import LoginForm from "./components/LoginForm";
import SignupForm from "./components/SignupForm";
import Header from "@/Layout/header";

const AuthenticationPage = () => {
  const [showForm, setShowForm] = useState("login");
  return (
    <>
      <Header />
      <div className=" mb-5">
        <Card className="max-w-140 pt-12 mx-auto border-none">
          <CardContent>
            <div className="my-8">
              <div className="relative mx-auto w-40 h-22.5">
                <Image
                  src="/logo.png"
                  alt="logo"
                  fill
                  unoptimized
                  className="object-cover"
                />
              </div>
            </div>
            <div>
              <Tabs
                defaultValue={showForm}
                value={showForm}
                onValueChange={(v) => {
                  setShowForm(v);
                }}
                className="w-full"
              >
                <TabsList className="w-full bg-white flex items-center justify-center">
                  <TabsTrigger
                    value="login"
                    className={cn(
                      "text-center flex cursor-pointer items-center justify-center w-full border-b-2 rounded-none shadow-none",
                      showForm === "login" &&
                        "border-b-[#ab8030] text-[#94A34B]"
                    )}
                  >
                    <span
                      className={cn(
                        "font-semibold",
                        showForm === "login" && " text-[#94A34B]"
                      )}
                    >
                      LOGIN
                    </span>
                  </TabsTrigger>
                  <TabsTrigger
                    value="sign-up"
                    className={cn(
                      "text-center flex items-center cursor-pointer justify-center w-full border-b-2 rounded-none shadow-none",
                      showForm === "sign-up" &&
                        "border-b-[#ab8030] text-[#94A34B]"
                    )}
                  >
                    <span
                      className={cn(
                        "font-semibold",
                        showForm === "sign-up" && " text-[#94A34B]"
                      )}
                    >
                      SIGN UP
                    </span>
                  </TabsTrigger>
                </TabsList>
                <TabsContent value="login">
                  <LoginForm setShowForm={setShowForm} />
                </TabsContent>
                <TabsContent value="sign-up">
                  <SignupForm setShowForm={setShowForm} />
                </TabsContent>
              </Tabs>
            </div>
          </CardContent>
        </Card>
      </div>
    </>
  );
};

export default AuthenticationPage;
