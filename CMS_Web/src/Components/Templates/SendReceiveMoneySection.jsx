import React from "react";
// Using Ionicons 5 (Io5) for the list checkmarks and a generic placeholder layout for the list icons
import { IoCheckmarkCircle } from "react-icons/io5";
import {
  BiTransfer,
  BiReceipt,
  BiMobileAlt,
  BiLeftDownArrowCircle,
} from "react-icons/bi";

export default function SendReceiveMoneySection() {
  // Transaction history item data structure matching the image layout
  const transactions = [
    {
      id: 1,
      type: "Transfer to Own Bank",
      account: "*** *** *** 1234",
      amount: "50,000.00 Ks",
      date: "31-Jan-2026",
      icon: "/smartBankingImg/logoBadge.svg",
    },
    {
      id: 2,
      type: "Transfer to Other Bank",
      account: "•••• •••• •••• 1234",
      amount: "150,000.00 Ks",
      date: "31-Jan-2026",
      icon: "/smartBankingImg/logoBadge.svg",
    },
    {
      id: 3,
      type: "Bill Payment",
      account: "•••• •••• •••• 1234",
      amount: "20,000.00 Ks",
      date: "31-Jan-2026",
      icon: "/smartBankingImg/logoBadge.svg",
    },
    {
      id: 4,
      type: "Mobile Top Up",
      account: "•••• •••• •••• 1234",
      amount: "10,000.00 Ks",
      date: "31-Jan-2026",
      icon: "/smartBankingImg/logoBadge.svg",
    },
    {
      id: 5,
      type: "Transfer to Other Bank",
      account: "•••• •••• •••• 1234",
      amount: "50,000.00 Ks",
      date: "31-Jan-2026",
      icon: "/smartBankingImg/logoBadge.svg",
    },
    {
      id: 6,
      type: "Bank Deposit",
      account: "•••• •••• •••• 1234",
      amount: "50,000.00 Ks",
      date: "31-Jan-2026",
      icon: "/smartBankingImg/logoBadge.svg",
    },
  ];

  return (
    <div className="bg-gradient-to-b from-[#f58c26] to-[#d83328]">
      <div className="min-h-screen cusContainer mx-auto  flex flex-col md:flex-row items-center justify-between p-6 md:p-12 gap-12 md:gap-24   selection:text-black">
        {/* LEFT: Text Content & Presentation Features */}
        <div className="flex flex-col max-w-lg text-white">
          <h2 className="text-4xl md:text-5xl font-bold tracking-tight mb-4 leading-[1.15]">
            Send & receive <br />
            money instantly
          </h2>
          <p className="text-amber-100/70 text-sm leading-relaxed mb-6">
            Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do{" "}
            <br className="hidden md:inline" />
            eiusmod tempor incididunt ut labore et.
          </p>

          {/* Feature Check List */}
          <ul className="flex flex-col gap-3.5">
            {["Malesuada Ipsum", "Vestibulum", "Parturient Lorem"].map(
              (item, index) => (
                <li
                  key={index}
                  className="flex items-center gap-3 text-sm font-medium text-amber-50/90">
                  <IoCheckmarkCircle
                    size={20}
                    className="text-[#cca462] flex-shrink-0"
                  />
                  <span>{item}</span>
                </li>
              ),
            )}
          </ul>
        </div>

        {/* RIGHT: Transaction Feed Stack */}
        <div className="w-full max-w-[380px] flex flex-col gap-3.5 max-h-[520px] overflow-y-auto pr-1 custom-scrollbar">
          {transactions.map((tx) => (
            <div
              key={tx.id}
              className="w-full bg-white rounded-xl p-3.5 flex items-center justify-between shadow-md border border-white/5 transform transition duration-200 hover:scale-[1.01]">
              {/* Left Content: Icon + Title info */}
              <div className="flex items-center gap-3.5">
                {/* Red Square Badge Container for Brand Logo/Icon */}
                <img src={tx.icon} alt="" />
                <div className="flex flex-col">
                  <span className="text-xs font-bold text-[#1a1412] tracking-tight">
                    {tx.type}
                  </span>
                  <span className="text-[10px] text-gray-400 font-medium tracking-wider mt-0.5">
                    {tx.account}
                  </span>
                </div>
              </div>

              {/* Right Content: Pricing / Date stamp */}
              <div className="flex flex-col items-end text-right">
                <span className="text-xs font-bold text-[#b52a32] tracking-tight">
                  {tx.amount}
                </span>
                <span className="text-[9px] text-gray-400 font-medium mt-1">
                  {tx.date}
                </span>
              </div>
            </div>
          ))}
        </div>
      </div>
    </div>
  );
}
