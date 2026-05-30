import React from "react";

const InternalTransferReminder = () => {
  return (
    <div className="bg-slate-50 p-4 rounded-md shadow-sm mt-4">
      <p className="font-bold text-gray-800 mb-2 uppercase">Reminder:</p>
      <ul className="list-decimal list-inside text-sm text-gray-800 space-y-1">
        <li className="">
          To ensure the security of your funds, if any suspicious activity is
          detected, our customer service team may contact you to verify the
          transfer. Please make sure you are reachable. If we are unable to
          reach you, your account may be temporarily frozen to protect your
          assets.
        </li>
        <li>
          The minimum internal transfer amount is 10 USDT. The maximum internal
          transfer amount must not exceed the available balance in your account.
        </li>
        <li>
          The maximum per internal transaction limit is 300,000 USDT, and the
          daily maximum limit is 1,000,000 USDT.
        </li>
        <li>
          Please ensure your device is secure to prevent any tampering or
          leakage of personal information.
        </li>
      </ul>
    </div>
  );
};

export default InternalTransferReminder;
