"use client";

import { CustomBreadcrumb } from "@/components/custom-breadcrumb";
import { Button } from "@/components/ui/button";

import useNotificationStore from "@/store/client/notification-store";
import { useFetchPlayer } from "@/store/server/player/queries";
import { useFetchPlayerNoti } from "@/store/server/setting/queries";
import { Bell, ChevronLeft } from "lucide-react";
import Image from "next/image";
import { useRouter } from "next/navigation";
import React, { useEffect } from "react";

const NotificationPage = () => {
  const { notificationIds, addNotification } = useNotificationStore();
  const { data: notifications, isLoading } = useFetchPlayerNoti();

  const { data: userData, isLoading: userDataLoading } = useFetchPlayer();
  const notificationData = notifications?.data.filter(
    (noti) =>
      new Date(noti?.CreatedAt).getTime() >=
      new Date(userData?.data?.CreatedAt as string).getTime()
  );
  const router = useRouter();

  useEffect(() => {
    if (!userDataLoading && !isLoading && notificationData) {
      const fetchedIds = notificationData.map((noti) => noti.Id);

      // Check if there's any new notification not stored in Zustand
      const hasNewNotification = fetchedIds.some(
        (id) => !notificationIds.includes(id)
      );

      if (hasNewNotification) {
        fetchedIds.forEach((id) => {
          if (!notificationIds.includes(id)) {
            addNotification(id);
          }
        });
      }
    }
  }, [
    notificationData,
    isLoading,
    userDataLoading,
    notificationIds,
    addNotification,
  ]);

  return (
    <>
      <div className="p-4 pb-20  ">
        <CustomBreadcrumb />

        <Button
          className="flex items-center gap-2"
          variant={"ghost"}
          onClick={() => router.back()}
        >
          <ChevronLeft />
          <span className="text-base">Notification</span>
        </Button>

        {isLoading ? (
          <p className="text-center mt-10 text-muted-foreground animate-pulse">
            Loading Player notifications...
          </p>
        ) : notificationData && notificationData?.length > 0 ? (
          <div className="mt-10 gap-y-4 flex flex-col-reverse">
            {notificationData.map((notification) => (
              <div
                key={notification.Id}
                className="bg-white rounded-lg shadow-md overflow-hidden"
              >
                <div className="p-4 flex flex-col border-b border-gray-200">
                  <div className="flex items-center gap-x-4">
                    <div className="flex items-center gap-x-1">
                      <Bell className="size-4" />{" "}
                      <h3 className="uppercase">{notification.Title}</h3>
                    </div>
                    <span className="text-sm text-muted-foreground">
                      {new Date(notification.CreatedAt).toLocaleString()}
                    </span>
                  </div>
                  <p className="mt-3 text-muted-foreground">
                    {notification.Message}
                  </p>
                </div>
              </div>
            ))}
          </div>
        ) : (
          <div className="mt-10 flex flex-col justify-center items-center">
            <Image
              src={"/assets/img/not_found_img.png"}
              alt="not found"
              width={150}
              height={150}
              priority
            />
            <p className="text-muted-foreground mt-4">No Data Found</p>
          </div>
        )}
      </div>
    </>
  );
};

export default NotificationPage;
