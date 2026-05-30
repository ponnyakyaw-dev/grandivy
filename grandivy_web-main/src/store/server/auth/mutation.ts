import { useMutation } from "@tanstack/react-query";
import axios, { AxiosError } from "axios";
import { toast } from "sonner";

interface RegisterType {
  username: string;
  password: string;
  name: string;
  invitationCode: string;
  fundPassword: string;
}

const register = async (payload: RegisterType) => {
  const response = await axios.post("/api/register", payload, {
    headers: {
      "Content-Type": "application/json",
    },
  });
  return response.data;
};

export const useRegister = () => {
  return useMutation({
    mutationFn: (payload: RegisterType) => register(payload),
    onSuccess: () => {
      toast.success("Registration successful!");
    },
    onError: (error) => {
      const errrMsg =
        error instanceof AxiosError
          ? error.response?.data.error.message || error.response?.data.error
          : "Registration Failed";

      toast.error(errrMsg);
    },
  });
};
