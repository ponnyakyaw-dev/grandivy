import React from "react";

const DepositReminder = () => {
  return (
    <div className=" mt-4">
      <p className="font-bold text-gray-800 mb-2 uppercase">Remind:</p>
      <ul className="list-decimal list-inside text-sm text-gray-800 space-y-1">
        <li>
          Please confirm your account. The minimum deposit amount is 100 USDT
        </li>
        <li>Make sure to use the payment method provided above</li>
        <li>
          During the payment process, note your payment order number and submit
          it for review. After submission, please wait for a confirmation
          notice.
        </li>
        <li>
          For other deposit methods, please contact customer service to confirm
          availability in your region.
        </li>
      </ul>
    </div>
  );
};

export default DepositReminder;
