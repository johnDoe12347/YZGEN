import React, { useState } from "react";

export default function EMICalculator() {
  const [amount, setAmount] = useState("");
  const [interestRate, setInterestRate] = useState("");
  const [periodYears, setPeriodYears] = useState("");
  const [periodMonths, setPeriodMonths] = useState("");

  // Results states
  const [monthlyEMI, setMonthlyEMI] = useState("---");
  const [totalInterest, setTotalInterest] = useState("---");
  const [totalPayment, setTotalPayment] = useState("---");

  const handleCalculate = (e) => {
    e.preventDefault();

    const principal = parseFloat(amount);
    const annualRate = parseFloat(interestRate);
    const years = parseFloat(periodYears) || 0;
    const months = parseFloat(periodMonths) || 0;

    // Total tenure in months
    const totalMonths = years * 12 + months;

    if (
      isNaN(principal) ||
      isNaN(annualRate) ||
      principal <= 0 ||
      annualRate <= 0 ||
      totalMonths <= 0
    ) {
      handleResetResults();
      return;
    }

    // Monthly interest rate
    const monthlyRate = annualRate / 12 / 100;

    // Standard reducing balance EMI formula: [P x r x (1+r)^n] / [(1+r)^n - 1]
    const emi =
      (principal * monthlyRate * Math.pow(1 + monthlyRate, totalMonths)) /
      (Math.pow(1 + monthlyRate, totalMonths) - 1);

    const totalPayable = emi * totalMonths;
    const totalInterestPayable = totalPayable - principal;

    // Formatter utility
    const formatCurrency = (num) =>
      num.toLocaleString(undefined, {
        minimumFractionDigits: 2,
        maximumFractionDigits: 2,
      });

    setMonthlyEMI(formatCurrency(emi));
    setTotalInterest(formatCurrency(totalInterestPayable));
    setTotalPayment(formatCurrency(totalPayable));
  };

  const handleResetResults = () => {
    setMonthlyEMI("---");
    setTotalInterest("---");
    setTotalPayment("---");
  };

  const handleResetAll = () => {
    setAmount("");
    setInterestRate("");
    setPeriodYears("");
    setPeriodMonths("");
    handleResetResults();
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
              value="EMI"
              className="w-full bg-white border border-gray-200 rounded-lg py-3 px-4 appearance-none focus:outline-none shadow-sm md:text-base text-sm pr-10 cursor-not-allowed opacity-90">
              <option value="EMI">EMI</option>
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

        {/* Period (Year) */}
        <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-4">
          <label className="font-bold text-base min-w-[200px]">
            Period (Year)
          </label>
          <input
            type="number"
            placeholder="Enter Period (Year)"
            value={periodYears}
            onChange={(e) => setPeriodYears(e.target.value)}
            className="w-full flex-1 bg-white border border-gray-200 rounded-lg py-3 px-4 focus:outline-none focus:ring-2 focus:ring-[#72001A] shadow-sm text-sm md:text-base placeholder-gray-400"
          />
        </div>

        {/* Period (Month) */}
        <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-4">
          <label className="font-bold text-base min-w-[200px]">
            Period (Month)
          </label>
          <input
            type="number"
            placeholder="Enter Period (Month)"
            value={periodMonths}
            onChange={(e) => setPeriodMonths(e.target.value)}
            className="w-full flex-1 bg-white border border-gray-200 rounded-lg py-3 px-4 focus:outline-none focus:ring-2 focus:ring-[#72001A] shadow-sm text-sm md:text-base placeholder-gray-400"
          />
        </div>

        {/* Action Buttons */}
        <div className="flex justify-end gap-3 pt-2">
          <button
            type="button"
            onClick={handleResetAll}
            className="px-8 py-2.5 border border-[#CCB59F] bg-[#FFF8ED] text-gray-800 font-medium rounded-lg hover:bg-[#F7EFE2] transition-colors shadow-sm min-w-[110px]">
            Reset
          </button>
          <button
            type="submit"
            className="px-8 py-2.5 bg-[#72001A] text-white font-medium rounded-lg hover:bg-[#590014] transition-colors shadow-sm min-w-[110px]">
            Calculate
          </button>
        </div>

        {/* Results Area */}
        <div className="space-y-4 pt-4">
          {/* Monthly EMI */}
          <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-4">
            <label className="font-bold text-base min-w-[200px]">
              Monthly EMI
            </label>
            <div className="w-full flex-1 bg-white border border-[#D1A0A7] rounded-lg py-3 px-4 text-right shadow-sm font-medium tracking-wide">
              {monthlyEMI}
            </div>
          </div>

          {/* Total Interest */}
          <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-4">
            <label className="font-bold text-base min-w-[200px]">
              Total Interest
            </label>
            <div className="w-full flex-1 bg-white border border-[#D1A0A7] rounded-lg py-3 px-4 text-right shadow-sm font-medium tracking-wide">
              {totalInterest}
            </div>
          </div>

          {/* Total Payment */}
          <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-4">
            <label className="font-bold text-base min-w-[200px]">
              Total Payment
            </label>
            <div className="w-full flex-1 bg-white border border-[#D1A0A7] rounded-lg py-3 px-4 text-right shadow-sm font-medium tracking-wide">
              {totalPayment}
            </div>
          </div>
        </div>
      </form>
    </div>
  );
}
