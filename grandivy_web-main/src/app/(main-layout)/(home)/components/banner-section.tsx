import Image from "next/image";
import React from "react";
import { Autoplay } from "swiper/modules";
import "swiper/css";
import banner from "@/assets/img/lottery cover.png";
import { Swiper, SwiperSlide } from "swiper/react";
import { useFetchSiteSetting } from "@/store/server/setting/queries";
import { Skeleton } from "@/components/ui/skeleton";

const BannerSection = () => {
  const { data, isLoading } = useFetchSiteSetting();

  return (
    <div className="bg-[#FAFDEB]">
      {isLoading ? (
        <Skeleton className="w-full h-[200px]" />
      ) : (
        <Swiper
          slidesPerView={1}
          modules={[Autoplay]}
          autoplay={{
            delay: 2500,
            disableOnInteraction: false,
          }}
          navigation
          pagination={{ clickable: true }}
          scrollbar={{ draggable: true }}
        >
          <SwiperSlide>
            <div className="relative w-full h-[200px]">
              <Image
                src={data?.Banner ? data.Banner : banner}
                alt="main banner"
                fill
                className="object-fill"
                sizes="100vw"
                priority
              />
            </div>
          </SwiperSlide>
          {data?.BannerTwo && (
            <SwiperSlide>
              <div className="relative w-full h-[200px]">
                <Image
                  src={data?.BannerTwo}
                  alt="main banner two"
                  fill
                  className="object-fill"
                  sizes="100vw"
                  priority
                />
              </div>
            </SwiperSlide>
          )}
        </Swiper>
      )}
    </div>
  );
};

export default BannerSection;
