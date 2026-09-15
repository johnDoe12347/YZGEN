import React, { useState } from "react";
// Importing specific icons from react-icons
import { IoChevronForward, IoArrowBack } from "react-icons/io5";
import { HiCheckCircle } from "react-icons/hi2";

export default function CardManagementPresentation() {
  // Mock state for the toggle switches on the mobile screen
  const [cards, setCards] = useState([
    {
      id: 1,
      type: "Credit Card",
      number: "0002500100199068",
      balance: "180,000.00 Ks",
      isGold: true,
      locked: false,
    },
    {
      id: 2,
      type: "Debit Card",
      number: "0002500100199068",
      balance: "180,000.00 Ks",
      isGold: false,
      locked: false,
    },
    {
      id: 3,
      type: "Debit Card",
      number: "0002500100199068",
      balance: "180,000.00 Ks",
      isGold: false,
      locked: true,
    },
    {
      id: 4,
      type: "Debit Card",
      number: "0002500100199068",
      balance: "180,000.00 Ks",
      isGold: false,
      locked: true,
    },
  ]);

  const toggleLock = (id) => {
    setCards(
      cards.map((card) =>
        card.id === id ? { ...card, locked: !card.locked } : card,
      ),
    );
  };

  return (
    <div className="bg-dark-red">
      <div className="min-h-screen   cusContainer flex mx-auto flex-col md:flex-row items-center justify-between p-6 md:p-12 gap-12  selection:text-black">
        {/* LEFT: Mobile Device Mockup Container */}
        <div className="  rounded-[45px] border-8 border-black overflow-hidden ring-1 ring-white/10 ">
          <img
            src="/smartBankingImg/cardManagement.svg"
            alt="card management img"
          />
        </div>

        {/* RIGHT: Text Content & Presentation Features */}
        <div className="flex flex-col max-w-lg text-white  s">
          <span className="text-nude text-sm font-semibold tracking-wider uppercase mb-1">
            Cards
          </span>
          <h2 className="text-5xl text-nude md:text-6xl font-bold tracking-tight mb-4 leading-[1.1]">
            Manage <br />
            your cards
          </h2>
          <p className="text-nude text-sm leading-relaxed mb-6">
            Amet minim mollit non deserunt ullamco est sit aliqua dolor do amet
            sint. Velit officia consequat duis enim velit mollit. Exercitation
            veniam consequat sunt nostrud amet.
          </p>

          {/* Feature List */}
          <ul className="flex flex-col gap-3.5">
            {["Malesuada Ipsum", "Vestibulum", "Parturient Lorem"].map(
              (item, index) => (
                <li
                  key={index}
                  className="flex items-center gap-3 text-sm font-medium text-amber-50/90">
                  <HiCheckCircle
                    size={20}
                    className="text-slate-100 flex-shrink-0"
                  />
                  <span>{item}</span>
                </li>
              ),
            )}
          </ul>
        </div>
      </div>
    </div>
  );
}
