const config = {
  apiService: process.env.NEXT_PUBLIC_API_SERVER || "",
  imagePrefix: process.env.NEXT_PUBLIC_IMAGE_PREFIX || "",
  trc20Link: process.env.NEXT_PUBLIC_TRC_20_LINK || "",
  erc20Link: process.env.NEXT_PUBLIC_ERC_20_LINK || "",
};

export default config;
