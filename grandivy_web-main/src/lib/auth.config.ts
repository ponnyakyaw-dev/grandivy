import Credentials from "next-auth/providers/credentials";
import { CredentialsSignin, type NextAuthConfig } from "next-auth";
import api from "axios";
import { axios } from "./axios";

// c3b47f6ed31142aa4ad4d9e3e71176ab0362beed87544635a5d03ebf36d5e884
// 971851fce06d71f59e8e2e37b68263e2a43083e001b2ea73134690c07e94816a
export default {
  providers: [
    Credentials({
      credentials: {
        username: {},
        password: {},
        deviceId: {},
        ipAddress: {},
        location: {},
        deviceType: {},
      },
      authorize: async (credentials) => {
        try {
          let user = null;

          const req = await api.post(
            `${process.env.NEXTAUTH_URL}api/login`,
            {
              username: credentials.username,
              password: credentials.password,
              deviceId: credentials.deviceId,
              ipAddress: credentials.ipAddress,
              location: credentials.location,
              deviceType: credentials.deviceType,
            },
            {
              headers: {
                "Content-Type": "application/json",
              },
              validateStatus: () => true, // prevent axios from throwing on non-2xx
            }
          );

          if (req.status !== 200) {
            const { message } = req.data;
            if (message?.trim() === "Invalid username or password.") {
              throw new InvalidUsernameOrPasswordError();
            } else if (message?.trim() === "User not found") {
              throw new UserNotFoundError();
            } else if (message?.trim().includes("Account is locked")) {
              throw new AccountIsLockError(message.trim());
            } else if (message?.trim().includes("User account has banned")) {
              throw new AccountBannedError(message.trim());
            }
            return null;
          }

          const data = req.data;

          const response = await axios.get(`/Players/${data.id}`);

          const userData = response.data;
          if (userData.Status === "Banned" || userData.IsLocked) {
            throw new AccountBannedError();
          }

          user = {
            id: userData.Id,
            username: userData.Username,
            fundPassword: userData.FundPassword,
            isLocked: userData.IsLocked,
            deviceId: credentials.deviceId as string,
          };

          if (!user) {
            return null;
          }

          return user;
        } catch (error) {
          if (error instanceof AccountBannedError) {
            throw new AccountBannedError();
          } else if (error instanceof TwoDeviceLoginError) {
            throw new TwoDeviceLoginError();
          } else if (error instanceof UserNotFoundError) {
            throw new UserNotFoundError();
          } else if (error instanceof InvalidUsernameOrPasswordError) {
            throw new InvalidUsernameOrPasswordError();
          } else if (error instanceof AccountIsLockError) {
            throw new AccountIsLockError(error.message);
          }
          return null;
        }
      },
    }),
  ],
  secret:
    process.env.NEXTAUTH_SECRET ||
    "44A2qHIylicUaoWgq9FLp5zwnt0WTZ1aAzxHaYr6dhc=",
  trustHost: true,
} satisfies NextAuthConfig;

export class AccountBannedError extends CredentialsSignin {
  type:
    | "AccessDenied"
    | "AdapterError"
    | "CallbackRouteError"
    | "ErrorPageLoop"
    | "EventError"
    | "InvalidCallbackUrl"
    | "CredentialsSignin"
    | "InvalidEndpoints"
    | "InvalidCheck"
    | "JWTSessionError"
    | "MissingAdapter"
    | "MissingAdapterMethods"
    | "MissingAuthorize"
    | "MissingSecret"
    | "OAuthAccountNotLinked"
    | "OAuthCallbackError"
    | "OAuthProfileParseError"
    | "SessionTokenError"
    | "OAuthSignInError"
    | "EmailSignInError"
    | "SignOutError"
    | "UnknownAction"
    | "UnsupportedStrategy"
    | "InvalidProvider"
    | "UntrustedHost"
    | "Verification"
    | "MissingCSRF"
    | "AccountNotLinked"
    | "DuplicateConditionalUI"
    | "MissingWebAuthnAutocomplete"
    | "WebAuthnVerificationError"
    | "ExperimentalFeatureNotEnabled" = "AccessDenied";
  code = "Account Banned! Please connect to Customer Service";
  message = "Account Banned! Please connect to Customer Service";
}

export class UserNotFoundError extends CredentialsSignin {
  type:
    | "AccessDenied"
    | "AdapterError"
    | "CallbackRouteError"
    | "ErrorPageLoop"
    | "EventError"
    | "InvalidCallbackUrl"
    | "CredentialsSignin"
    | "InvalidEndpoints"
    | "InvalidCheck"
    | "JWTSessionError"
    | "MissingAdapter"
    | "MissingAdapterMethods"
    | "MissingAuthorize"
    | "MissingSecret"
    | "OAuthAccountNotLinked"
    | "OAuthCallbackError"
    | "OAuthProfileParseError"
    | "SessionTokenError"
    | "OAuthSignInError"
    | "EmailSignInError"
    | "SignOutError"
    | "UnknownAction"
    | "UnsupportedStrategy"
    | "InvalidProvider"
    | "UntrustedHost"
    | "Verification"
    | "MissingCSRF"
    | "AccountNotLinked"
    | "DuplicateConditionalUI"
    | "MissingWebAuthnAutocomplete"
    | "WebAuthnVerificationError"
    | "ExperimentalFeatureNotEnabled" = "AccessDenied";
  code = "User not found! Register first";
  message = "User not found! Register first";
}

export class InvalidUsernameOrPasswordError extends CredentialsSignin {
  type:
    | "AccessDenied"
    | "AdapterError"
    | "CallbackRouteError"
    | "ErrorPageLoop"
    | "EventError"
    | "InvalidCallbackUrl"
    | "CredentialsSignin"
    | "InvalidEndpoints"
    | "InvalidCheck"
    | "JWTSessionError"
    | "MissingAdapter"
    | "MissingAdapterMethods"
    | "MissingAuthorize"
    | "MissingSecret"
    | "OAuthAccountNotLinked"
    | "OAuthCallbackError"
    | "OAuthProfileParseError"
    | "SessionTokenError"
    | "OAuthSignInError"
    | "EmailSignInError"
    | "SignOutError"
    | "UnknownAction"
    | "UnsupportedStrategy"
    | "InvalidProvider"
    | "UntrustedHost"
    | "Verification"
    | "MissingCSRF"
    | "AccountNotLinked"
    | "DuplicateConditionalUI"
    | "MissingWebAuthnAutocomplete"
    | "WebAuthnVerificationError"
    | "ExperimentalFeatureNotEnabled" = "AccessDenied";
  code = "Invalid username or password";
  message = "Invalid username or password";
}

export class AccountIsLockError extends CredentialsSignin {
  type:
    | "AccessDenied"
    | "AdapterError"
    | "CallbackRouteError"
    | "ErrorPageLoop"
    | "EventError"
    | "InvalidCallbackUrl"
    | "CredentialsSignin"
    | "InvalidEndpoints"
    | "InvalidCheck"
    | "JWTSessionError"
    | "MissingAdapter"
    | "MissingAdapterMethods"
    | "MissingAuthorize"
    | "MissingSecret"
    | "OAuthAccountNotLinked"
    | "OAuthCallbackError"
    | "OAuthProfileParseError"
    | "SessionTokenError"
    | "OAuthSignInError"
    | "EmailSignInError"
    | "SignOutError"
    | "UnknownAction"
    | "UnsupportedStrategy"
    | "InvalidProvider"
    | "UntrustedHost"
    | "Verification"
    | "MissingCSRF"
    | "AccountNotLinked"
    | "DuplicateConditionalUI"
    | "MissingWebAuthnAutocomplete"
    | "WebAuthnVerificationError"
    | "ExperimentalFeatureNotEnabled" = "AccessDenied";
  code = "Your account is locked";
  message = "Your account is locked";
  constructor(message: string) {
    super(message);
    this.code = message;
    this.message = message;
  }
}

export class TwoDeviceLoginError extends CredentialsSignin {
  type:
    | "AccessDenied"
    | "AdapterError"
    | "CallbackRouteError"
    | "ErrorPageLoop"
    | "EventError"
    | "InvalidCallbackUrl"
    | "CredentialsSignin"
    | "InvalidEndpoints"
    | "InvalidCheck"
    | "JWTSessionError"
    | "MissingAdapter"
    | "MissingAdapterMethods"
    | "MissingAuthorize"
    | "MissingSecret"
    | "OAuthAccountNotLinked"
    | "OAuthCallbackError"
    | "OAuthProfileParseError"
    | "SessionTokenError"
    | "OAuthSignInError"
    | "EmailSignInError"
    | "SignOutError"
    | "UnknownAction"
    | "UnsupportedStrategy"
    | "InvalidProvider"
    | "UntrustedHost"
    | "Verification"
    | "MissingCSRF"
    | "AccountNotLinked"
    | "DuplicateConditionalUI"
    | "MissingWebAuthnAutocomplete"
    | "WebAuthnVerificationError"
    | "ExperimentalFeatureNotEnabled" = "AccessDenied";
  code =
    "You are logging in other device. Please first logout from other device and then login again";
  message =
    "You are logging in other device. Please first logout from other device and then login again";
}
