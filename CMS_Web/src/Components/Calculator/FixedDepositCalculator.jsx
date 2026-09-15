import React, { useState } from "react";

export default function FixedDepositCalculator() {
  const [amount, setAmount] = useState("");
  const [interestRate, setInterestRate] = useState("");
  const [periodDays, setPeriodDays] = useState("");
  const [interestPerPeriod, setInterestPerPeriod] = useState("---");

  const handleCalculate = (e) => {
    e.preventDefault();

    const principal = parseFloat(amount);
    const annualRate = parseFloat(interestRate);
    const days = parseFloat(periodDays);

    if (
      isNaN(principal) ||
      isNaN(annualRate) ||
      isNaN(days) ||
      principal <= 0 ||
      annualRate <= 0 ||
      days <= 0
    ) {
      setInterestPerPeriod("---");
      return;
    }

    // Fixed Deposit Simple Interest formula based on days: (P * R * T) / (100 * 365)
    const totalInterest = (principal * annualRate * days) / (100 * 365);

    setInterestPerPeriod(
      totalInterest.toLocaleString(undefined, {
        minimumFractionDigits: 2,
        maximumFractionDigits: 2,
      }),
    );
  };

  const handleReset = () => {
    setAmount("");
    setInterestRate("");
    setPeriodDays("");
    setInterestPerPeriod("---");
  };

  return (
    <div className="min-h-screen bg-[#FFFBEA] flex flex-col items-center justify-center p-6 text-[#2D2D2D] ">
      {/* Header Section */}
      <div className="text-center mb-10">
        <h1 className="text-4xl font-bold mb-3 tracking-tight">Calculator</h1>
        <p className="text-gray-600 text-sm md:text-base max-w-md mx-auto">
          Calculate loans, interest, and savings to make informed financial
          decisions.
        </p>
      </div>

      {/* Form Container */}
      <form onSubmit={handleCalculate} className="w-full max-w-3xl space-y-6">
        {/* Calculator Type */}
        <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-4">
          <label className="font-bold text-base min-w-[200px]">
            Calculator Type
          </label>
          <div className="relative flex-1 w-full">
            <select
              disabled
              value="Fixed Deposit"
              className="w-full bg-white border border-gray-200 rounded-lg py-3 px-4 appearance-none focus:outline-none shadow-sm text-sm md:text-base pr-10 cursor-not-allowed opacity-90">
              <option value="Fixed Deposit">Fixed Deposit</option>
            </select>
            <div className="absolute inset-y-0 right-4 flex items-center pointer-events-none">
              <svg
                className="w-4 h-4 text-[#72001A]"
                fill="currentColor"
                viewBox="0 0 20 20">
                <path
                  fillRule="evenodd"
                  d="M5.293 7.293a1 1 0 011.414 0L10 10.586l3.293-3.293a1 1 0 111.414 1.414l-4 4a1 1 0 01-1.414 0l-4-4a1 1 0 010-1.414z"
                  clipRule="evenodd"
                />
              </svg>
            </div>
          </div>
        </div>

        {/* Amount */}
        <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-4">
          <label className="font-bold text-base min-w-[200px]">Amount</label>
          <input
            type="number"
            placeholder="Enter Amount"
            value={amount}
            onChange={(e) => setAmount(e.target.value)}
            className="w-full flex-1 bg-white border border-gray-200 rounded-lg py-3 px-4 focus:outline-none focus:ring-2 focus:ring-[#72001A] shadow-sm text-sm md:text-base placeholder-gray-400"
          />
        </div>

        {/* Interest Rate */}
        <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-4">
          <label className="font-bold text-base min-w-[200px]">
            Interest Rate (%)
          </label>
          <input
            type="number"
            step="0.01"
            placeholder="Enter Interest Rate"
            value={interestRate}
            onChange={(e) => setInterestRate(e.target.value)}
            className="w-full flex-1 bg-white border border-gray-200 rounded-lg py-3 px-4 focus:outline-none focus:ring-2 focus:ring-[#72001A] shadow-sm text-sm md:text-base placeholder-gray-400"
          />
        </div>

        {/* Period (Days) */}
        <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-4">
          <label className="font-bold text-base min-w-[200px]">
            Period (Days)
          </label>
          <input
            type="number"
            placeholder="Enter Period Day"
            value={periodDays}
            onChange={(e) => setPeriodDays(e.target.value)}
            className="w-full flex-1 bg-white border border-gray-200 rounded-lg py-3 px-4 focus:outline-none focus:ring-2 focus:ring-[#72001A] shadow-sm text-sm md:text-base placeholder-gray-400"
          />
        </div>

        {/* Action Buttons */}
        <div className="flex justify-end gap-3 pt-2">
          <button
            type="button"
            onClick={handleReset}
            className="px-8 py-2.5 border border-[#CCB59F] bg-[#FFF8ED] text-gray-800 font-medium rounded-lg hover:bg-[#F7EFE2] transition-colors shadow-sm min-w-[110px]">
            Reset
          </button>
          <button
            type="submit"
            className="px-8 py-2.5 bg-[#72001A] text-white font-medium rounded-lg hover:bg-[#590014] transition-colors shadow-sm min-w-[110px]">
            Calculate
          </button>
        </div>

        {/* Result Area */}
        <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-4 pt-4">
          <label className="font-bold text-base min-w-[200px]">
            Interest Per Period
          </label>
          <div className="w-full flex-1 bg-white border border-[#D1A0A7] rounded-lg py-3 px-4 text-right shadow-sm font-medium tracking-wide">
            {interestPerPeriod}
          </div>
        </div>
      </form>
    </div>
  );
}
