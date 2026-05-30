import {
  Form,
  FormControl,
  FormField,
  FormItem,
  FormLabel,
  FormMessage,
} from "@/components/ui/form";
import { Input } from "@/components/ui/input";
import { zodResolver } from "@hookform/resolvers/zod";
import React from "react";
import { useForm } from "react-hook-form";
import z from "zod/v3";
import { useFetchPlayer } from "@/store/server/player/queries";

const FormSchema = z.object({
  username: z.string(),
  name: z.string(),
});

const AccountDetailForm = () => {
  const { data: userData } = useFetchPlayer();

  const form = useForm<z.infer<typeof FormSchema>>({
    resolver: zodResolver(FormSchema),
    defaultValues: {
      username: "",
      name: "",
    },
    values: userData?.data
      ? {
          username: userData.data.Username ?? "",
          name: userData.data.Name ?? "",
        }
      : undefined, // keep defaultValues until data arrives
  });

  return (
    <div>
      <h2 className="text-lg my-3">Account</h2>
      <Form {...form}>
        <form className="space-y-4 mt-3">
          <FormField
            control={form.control}
            name="username"
            render={({ field }) => (
              <FormItem>
                <FormLabel>Username</FormLabel>
                <FormControl>
                  <Input
                    readOnly
                    className=" pointer-events-none"
                    placeholder="Enter username"
                    {...field}
                  />
                </FormControl>
                <FormMessage />
              </FormItem>
            )}
          />
          <FormField
            control={form.control}
            name="name"
            render={({ field }) => (
              <FormItem>
                <FormLabel>Name</FormLabel>
                <FormControl>
                  <Input
                    readOnly
                    className=" pointer-events-none"
                    placeholder="Enter name"
                    {...field}
                  />
                </FormControl>
                <FormMessage />
              </FormItem>
            )}
          />
        </form>
      </Form>
    </div>
  );
};

export default AccountDetailForm;
