import NextAuth, { DefaultSession } from "next-auth";
import "next-auth/jwt";
import authConfig from "./auth.config";

declare module "next-auth" {
  interface User {
    id?: string;
    username: string;
    fundPassword: string;
    isLocked: boolean;
    deviceId: string;
  }

  interface AdapterUser {
    id: string;
    username: string;
    fundPassword: string;
    isLocked: boolean;
    deviceId: string;
  }

  interface Session {
    user: {
      id: string;
      username: string;
      fundPassword: string;
      isLocked: boolean;
      deviceId: string;
    } & DefaultSession["user"];
  }
}
declare module "next-auth/jwt" {
  interface JWT {
    id?: string;
    username?: string;
    fundPassword?: string;
    isLocked?: boolean;
    deviceId: string;
  }
}

export const { auth, handlers, signIn, signOut } = NextAuth({
  session: { strategy: "jwt" },
  ...authConfig,
  callbacks: {
    async jwt({ token, user, trigger, session }) {
      if (trigger === "update" && session?.username) {
        token.username = session?.username;
        token.fundPassword = session?.fundPassword;
        token.isLocked = session?.isLocked;
        token.deviceId = session.deviceId;
      }
      if (user) {
        token.id = user?.id;
        token.username = user?.username;
        token.fundPassword = user?.fundPassword;
        token.isLocked = user?.isLocked;
        token.deviceId = user.deviceId;
      }
      return token;
    },
    async session({ session, token }) {
      session.user.id = token.id!;
      session.user.username = token.username!;
      session.user.fundPassword = token.fundPassword!;
      session.user.deviceId = token.deviceId!;
      session.user.isLocked = token.isLocked!;

      return session;
    },
  },
});
