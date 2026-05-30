import React from "react";

const WithDrawReminder = () => {
  return (
    <div className="bg-slate-50 p-4 rounded-md shadow-sm mt-4">
      <p className="font-bold text-gray-800 mb-2 uppercase">Remind:</p>
      <ul className="list-decimal list-inside text-sm text-gray-800 space-y-1">
        <li>
          <span className="font-semibold">Maximum withdrawal amount:</span>{" "}
          500,000 USDT per day.
        </li>
        <li>
          <span className="font-semibold">Minimum withdrawal amount:</span> 20
          USDT
        </li>
        <li>
          <span className="font-semibold">
            Please confirm your name and USDT receiving address
          </span>{" "}
          before submitting a request.
        </li>
        <li>
          <span className="font-semibold">Please be aware</span> that handling
          fees apply to withdrawals.
        </li>
      </ul>
    </div>
  );
};

export default WithDrawReminder;
