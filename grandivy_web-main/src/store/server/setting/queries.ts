import { useQuery } from "@tanstack/react-query";
import axios from "axios";

interface SiteSettingType {
  data: {
    Title: string;
    Logo: string;
    Banner: string;
    BannerTwo: string;
    BannerText: string;
    ContactUsLink: string;
    TrcwalletAddress: string;
    TrcqrCode: string;
    ErcqrCode: string;
    ErcwalletAddress: string;
    Id: string;
    CreatedAt: string;
  };
}

const fetchSetting = async (): Promise<SiteSettingType> => {
  const response = await axios.get("/api/settings", {
    timeout: 10000,
    headers: {
      "Content-Type": "application/json",
    },
  });

  return response.data;
};

export const useFetchSiteSetting = () => {
  return useQuery({
    queryKey: ["settings"],
    queryFn: fetchSetting,
    select: (data) => data.data,
  });
};

interface IpRouteDataType {
  ip: string;
  location: {
    country: string;
    region: string;
    city: string;
    lat: number;
    lng: number;
    postalCode: string;
    timezone: string;
    geonameId: number;
  };
  as: {
    asn: number;
    name: string;
    route: string;

    domain: string;
    type: string;
  };
  isp: string;
}
interface IpRouteType {
  ipAddress: string;
  city: string;
  region: string;
  country: string;
}

const fetchipAddress = async (): Promise<IpRouteDataType> => {
  const response = await axios.get(
    `${process.env.NEXT_PUBLIC_API_IP_URL}/country,city?apiKey=${process.env.NEXT_PUBLIC_API_IP_KEY}`,
    {
      timeout: 10000,
      headers: {
        "Content-Type": "application/json",
      },
    }
  );

  return response.data;
};

export const useFetchIpAddres = () => {
  return useQuery({
    queryKey: ["ip-address"],
    queryFn: fetchipAddress,
    select: (data): IpRouteType => ({
      ipAddress: data.ip,
      city: data.location.city,
      region: data.location.region,
      country: data.location.country,
    }),
  });
};

interface NotificationType {
  data: {
    Id: string;
    Title: string;
    Message: string;
    IsForAll: boolean;
    CreatedAt: string;
  }[];
}

const fetchPlayerNotification = async (): Promise<NotificationType> => {
  const response = await axios.get(`/api/player/notification`, {
    timeout: 10000,
    headers: {
      "Content-Type": "application/json",
    },
  });
  return response.data;
};

export const useFetchPlayerNoti = () => {
  return useQuery({
    queryKey: ["player", "notification"],
    queryFn: fetchPlayerNotification,
  });
};

interface CheckActiveUserType {
  data: {
    userId: string;
    deviceId: string;
    lastActive: string;
  };
}

const checkActiveUser = async (): Promise<CheckActiveUserType> => {
  const response = await axios.get(`/api/site-settings/check-active`, {
    timeout: 10000,
    headers: {
      "Content-Type": "application/json",
    },
  });
  return response.data;
};

export const useCheckActiveUser = () => {
  return useQuery({
    queryKey: ["check-active"],
    queryFn: checkActiveUser,
    select: (data) => data.data,
    refetchInterval: 10000, // refetch every 10s
    refetchOnWindowFocus: true,
  });
};
