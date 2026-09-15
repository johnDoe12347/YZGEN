import React, { useState } from 'react';

export default function ExchangeCalculator() {
  const [fromCurrency, setFromCurrency] = useState('');
  const [toCurrency, setToCurrency] = useState('');
  const [amount, setAmount] = useState('');
  const [result, setResult] = useState('---');

  // Sample hardcoded base rates relative to 1 USD for functioning local math
  const exchangeRates = {
    USD: 1.0,
    EUR: 0.92,
    GBP: 0.78,
    JPY: 155.4,
  };

  const handleCalculate = (e) => {
    e.preventDefault();

    const inputAmount = parseFloat(amount);
    if (!fromCurrency || !toCurrency || isNaN(inputAmount) || inputAmount <= 0) {
      setResult('---');
      return;
    }

    if (fromCurrency === toCurrency) {
      setResult(inputAmount.toLocaleString(undefined, { minimumFractionDigits: 2, maximumFractionDigits: 2 }));
      return;
    }

    // Convert to USD base first, then to destination currency
    const amountInUSD = inputAmount / exchangeRates[fromCurrency];
    const convertedAmount = amountInUSD * exchangeRates[toCurrency];

    setResult(
      convertedAmount.toLocaleString(undefined, {
        minimumFractionDigits: 2,
        maximumFractionDigits: 2,
      })
    );
  };

  const handleReset = () => {
    setFromCurrency('');
    setToCurrency('');
    setAmount('');
    setResult('---');
  };

  return (
    <div className="min-h-screen bg-[#FFFBEA] flex flex-col items-center justify-center p-6 text-[#2D2D2D] ">
      {/* Header Section */}
      <div className="text-center mb-10">
        <h1 className="text-4xl font-bold mb-3 tracking-tight">Calculator</h1>
        <p className="text-gray-600 md:text-base text-sm max-w-md mx-auto">
          Calculate loans, interest, and savings to make informed financial decisions.
        </p>
      </div>

      {/* Form Container */}
      <form onSubmit={handleCalculate} className="w-full max-w-3xl space-y-6">
        
        {/* Calculator Type */}
        <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-4">
          <label className="font-bold text-base min-w-[200px]">Calculator Type</label>
          <div className="relative flex-1 w-full">
            <select
              disabled
              value="Exchange"
              className="w-full bg-white border border-gray-200 rounded-lg py-3 px-4 appearance-none focus:outline-none shadow-sm md:text-base text-sm pr-10 cursor-not-allowed opacity-90"
            >
              <option value="Exchange">Exchange</option>
            </select>
            <div className="absolute inset-y-0 right-4 flex items-center pointer-events-none">
              <svg className="w-4 h-4 text-[#72001A]" fill="currentColor" viewBox="0 0 20 20">
                <path fillRule="evenodd" d="M5.293 7.293a1 1 0 011.414 0L10 10.586l3.293-3.293a1 1 0 111.414 1.414l-4 4a1 1 0 01-1.414 0l-4-4a1 1 0 010-1.414z" clipRule="evenodd" />
              </svg>
            </div>
          </div>
        </div>

        {/* From Currency */}
        <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-4">
          <label className="font-bold text-base min-w-[200px]">From Currency</label>
          <div className="relative flex-1 w-full">
            <select
              value={fromCurrency}
              onChange={(e) => setFromCurrency(e.target.value)}
              className="w-full bg-white border border-gray-200 rounded-lg py-3 px-4 appearance-none focus:outline-none focus:ring-2 focus:ring-[#72001A] shadow-sm text-sm md:text-base pr-10"
            >
              <option value="" disabled hidden>Select Currency</option>
              <option value="USD">USD - US Dollar</option>
              <option value="EUR">EUR - Euro</option>
              <option value="GBP">GBP - British Pound</option>
              <option value="JPY">JPY - Japanese Yen</option>
            </select>
            <div className="absolute inset-y-0 right-4 flex items-center pointer-events-none">
              <svg className="w-4 h-4 text-[#72001A]" fill="currentColor" viewBox="0 0 20 20">
                <path fillRule="evenodd" d="M5.293 7.293a1 1 0 011.414 0L10 10.586l3.293-3.293a1 1 0 111.414 1.414l-4 4a1 1 0 01-1.414 0l-4-4a1 1 0 010-1.414z" clipRule="evenodd" />
              </svg>
            </div>
          </div>
        </div>

        {/* To Currency */}
        <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-4">
          <label className="font-bold text-base min-w-[200px]">To Currency</label>
          <div className="relative flex-1 w-full">
            <select
              value={toCurrency}
              onChange={(e) => setToCurrency(e.target.value)}
              className="w-full bg-white border border-gray-200 rounded-lg py-3 px-4 appearance-none focus:outline-none focus:ring-2 focus:ring-[#72001A] shadow-sm text-sm md:text-base pr-10"
            >
              <option value="" disabled hidden>Select Currency</option>
              <option value="USD">USD - US Dollar</option>
              <option value="EUR">EUR - Euro</option>
              <option value="GBP">GBP - British Pound</option>
              <option value="JPY">JPY - Japanese Yen</option>
            </select>
            <div className="absolute inset-y-0 right-4 flex items-center pointer-events-none">
              <svg className="w-4 h-4 text-[#72001A]" fill="currentColor" viewBox="0 0 20 20">
                <path fillRule="evenodd" d="M5.293 7.293a1 1 0 011.414 0L10 10.586l3.293-3.293a1 1 0 111.414 1.414l-4 4a1 1 0 01-1.414 0l-4-4a1 1 0 010-1.414z" clipRule="evenodd" />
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

        {/* Action Buttons */}
        <div className="flex justify-end gap-3 pt-2">
          <button
            type="button"
            onClick={handleReset}
            className="px-8 py-2.5 border border-[#CCB59F] bg-[#FFF8ED] text-gray-800 font-medium rounded-lg hover:bg-[#F7EFE2] transition-colors shadow-sm min-w-[110px]"
          >
            Reset
          </button>
          <button
            type="submit"
            className="px-8 py-2.5 bg-[#72001A] text-white font-medium rounded-lg hover:bg-[#590014] transition-colors shadow-sm min-w-[110px]"
          >
            Calculate
          </button>
        </div>

        {/* Result Area */}
        <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-4 pt-4">
          <label className="font-bold text-base min-w-[200px]">Result</label>
          <div className="w-full flex-1 bg-white border border-[#D1A0A7] rounded-lg py-3 px-4 text-right shadow-sm font-medium tracking-wide">
            {result}
          </div>
        </div>

        {/* Footnote Timestamp */}
        <div className="text-right text-xs text-gray-700 font-medium pr-1 pt-1">
          This result is calculated by 10-Jul-2026 10:12:28 AM data exchange rate.
        </div>

      </form>
    </div>
  );
}