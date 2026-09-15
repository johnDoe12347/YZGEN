// import React, { useState, useEffect } from "react";
// import { useLoanCalculator } from "../../Hooks/useLoanCalculator";

// export default function Calculator() {
//   const { data: apiRules = [], isLoading } = useLoanCalculator();
//   const [calculatorType, setCalculatorType] = useState("Saving Calculator");
//   const [amount, setAmount] = useState("");
//   const [interestRate, setInterestRate] = useState("");

//   // Specific Form inputs
//   const [periodYears, setPeriodYears] = useState("");
//   const [periodMonths, setPeriodMonths] = useState("");
//   const [periodDays, setPeriodDays] = useState("");
//   const [fromCurrency, setFromCurrency] = useState("");
//   const [toCurrency, setToCurrency] = useState("");

//   // Results state
//   const [results, setResults] = useState({});

//   // Clear states when switching calculator types
//   useEffect(() => {
//     setAmount("");
//     setInterestRate("");
//     setPeriodYears("");
//     setPeriodMonths("");
//     setPeriodDays("");
//     setFromCurrency("");
//     setToCurrency("");
//     setResults({});
//   }, [calculatorType]);

//   const handleCalculate = (e) => {
//     e.preventDefault();
//     const p = parseFloat(amount);
//     const r = parseFloat(interestRate);

//     const format = (num) =>
//       num.toLocaleString(undefined, {
//         minimumFractionDigits: 2,
//         maximumFractionDigits: 2,
//       });

//     if (calculatorType === "Saving Calculator") {
//       if (isNaN(p) || isNaN(r) || p <= 0 || r <= 0) return;
//       const monthlyInt = (p * (r / 100)) / 12;
//       setResults({ "Interest Per Month": format(monthlyInt) });
//     } else if (calculatorType === "EMI") {
//       const y = parseFloat(periodYears) || 0;
//       const m = parseFloat(periodMonths) || 0;
//       const totalMonths = y * 12 + m;
//       if (isNaN(p) || isNaN(r) || p <= 0 || r <= 0 || totalMonths <= 0) return;

//       const monthlyRate = r / 12 / 100;
//       const emi =
//         (p * monthlyRate * Math.pow(1 + monthlyRate, totalMonths)) /
//         (Math.pow(1 + monthlyRate, totalMonths) - 1);
//       const totalPay = emi * totalMonths;

//       setResults({
//         "Monthly EMI": format(emi),
//         "Total Interest": format(totalPay - p),
//         "Total Payment": format(totalPay),
//       });
//     } else if (calculatorType === "Loan") {
//       if (isNaN(p) || isNaN(r) || p <= 0 || r <= 0) return;
//       const totalInt = p * (r / 100);
//       setResults({
//         "Total Interest": format(totalInt),
//         "Total Payment": format(p + totalInt),
//       });
//     } else if (calculatorType === "Exchange") {
//       const inputAmt = parseFloat(amount);
//       if (!fromCurrency || !toCurrency || isNaN(inputAmt) || inputAmt <= 0)
//         return;

//       const exchangeRule = apiRules.find(
//         (rule) => rule.rule_type === "Exchange",
//       );
//       if (!exchangeRule) return;

//       const rates = exchangeRule.rules.rates;
//       // Converting USD (2100) -> MMK (1) -> THB (133.5)
//       const amountInBase =
//         fromCurrency === "MMK" ? inputAmt : inputAmt * rates[fromCurrency];
//       const converted =
//         toCurrency === "MMK" ? amountInBase : amountInBase / rates[toCurrency];

//       setResults({ Result: format(converted) });
//     } else if (calculatorType === "Fixed Deposit") {
//       const d = parseFloat(periodDays);
//       if (isNaN(p) || isNaN(r) || isNaN(d) || p <= 0 || r <= 0 || d <= 0)
//         return;
//       const fdInterest = (p * r * d) / (100 * 365);
//       setResults({ "Interest Per Period": format(fdInterest) });
//     }
//   };

//   const handleReset = () => {
//     setAmount("");
//     setInterestRate("");
//     setPeriodYears("");
//     setPeriodMonths("");
//     setPeriodDays("");
//     setFromCurrency("");
//     setToCurrency("");
//     setResults({});
//   };

//   // Extract currency rules directly from the TanStack query data
//   const exchangeRule = apiRules.find((rule) => rule.rule_type === "Exchange");
//   const currencyKeys = exchangeRule?.rules?.rates
//     ? Object.keys(exchangeRule.rules.rates)
//     : ["MMK", "THB", "USD", "EUR"];
//   const formattedApiDate = exchangeRule?.rules?.date || "2026-06-25";

//   if (isLoading) {
//     return (
//       <div className="min-h-screen bg-[#FFFBEA] flex items-center justify-center  s text-gray-500">
//         Loading configuration rules...
//       </div>
//     );
//   }

//   return (
//     <div className="min-h-screen bg-[#FFFBEA] flex flex-col items-center justify-center p-6 text-[#2D2D2D]  s">
//       <div className="text-center mb-10">
//         <h1 className="text-4xl font-bold mb-3 tracking-tight">Calculator</h1>
//         <p className="text-gray-600 text-sm md:text-base max-w-md mx-auto">
//           Calculate loans, interest, and savings to make informed financial
//           decisions.
//         </p>
//       </div>

//       <form onSubmit={handleCalculate} className="w-full max-w-3xl space-y-6">
//         {/* Calculator Type */}
//         <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-4">
//           <label className="font-bold text-base min-w-[200px]">
//             Calculator Type
//           </label>
//           <div className="relative flex-1 w-full">
//             <select
//               value={calculatorType}
//               onChange={(e) => setCalculatorType(e.target.value)}
//               className="w-full bg-white border border-gray-200 rounded-lg py-3 px-4 appearance-none focus:outline-none focus:ring-2 focus:ring-[#72001A] shadow-sm text-sm md:text-base pr-10 font-medium">
//               {/* If your API doesn't return Saving Calculator explicitly, you can keep a default or map them entirely from the API: */}
//               <option value="Saving Calculator">Saving Calculator</option>

//               {/* Dynamically render option values matching each 'rule_type' from your API */}
//               {apiRules.map((rule) => (
//                 <option key={rule.id} value={rule.rule_type}>
//                   {rule.rule_type}
//                 </option>
//               ))}
//             </select>

//             <div className="absolute inset-y-0 right-4 flex items-center pointer-events-none">
//               <svg
//                 className="w-4 h-4 text-[#72001A]"
//                 fill="currentColor"
//                 viewBox="0 0 20 20">
//                 <path
//                   fillRule="evenodd"
//                   d="M5.293 7.293a1 1 0 011.414 0L10 10.586l3.293-3.293a1 1 0 111.414 1.414l-4 4a1 1 0 01-1.414 0l-4-4a1 1 0 010-1.414z"
//                   clipRule="evenodd"
//                 />
//               </svg>
//             </div>
//           </div>
//         </div>

//         {/* From Currency (Exchange Only) */}
//         {calculatorType === "Exchange" && (
//           <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-4">
//             <label className="font-bold text-base min-w-[200px]">
//               From Currency
//             </label>
//             <div className="relative flex-1 w-full">
//               <select
//                 value={fromCurrency}
//                 onChange={(e) => setFromCurrency(e.target.value)}
//                 className="w-full bg-white border border-gray-200 rounded-lg py-3 px-4 appearance-none focus:outline-none focus:ring-2 focus:ring-[#72001A] shadow-sm text-sm md:text-base pr-10">
//                 <option value="" disabled hidden>
//                   Select Currency
//                 </option>
//                 {currencyKeys.map((curr) => (
//                   <option key={curr} value={curr}>
//                     {curr}
//                   </option>
//                 ))}
//               </select>
//               <div className="absolute inset-y-0 right-4 flex items-center pointer-events-none">
//                 <svg
//                   className="w-4 h-4 text-[#72001A]"
//                   fill="currentColor"
//                   viewBox="0 0 20 20">
//                   <path
//                     fillRule="evenodd"
//                     d="M5.293 7.293a1 1 0 011.414 0L10 10.586l3.293-3.293a1 1 0 111.414 1.414l-4 4a1 1 0 01-1.414 0l-4-4a1 1 0 010-1.414z"
//                     clipRule="evenodd"
//                   />
//                 </svg>
//               </div>
//             </div>
//           </div>
//         )}

//         {/* To Currency (Exchange Only) */}
//         {calculatorType === "Exchange" && (
//           <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-4">
//             <label className="font-bold text-base min-w-[200px]">
//               To Currency
//             </label>
//             <div className="relative flex-1 w-full">
//               <select
//                 value={toCurrency}
//                 onChange={(e) => setToCurrency(e.target.value)}
//                 className="w-full bg-white border border-gray-200 rounded-lg py-3 px-4 appearance-none focus:outline-none focus:ring-2 focus:ring-[#72001A] shadow-sm text-sm md:text-base pr-10">
//                 <option value="" disabled hidden>
//                   Select Currency
//                 </option>
//                 {currencyKeys.map((curr) => (
//                   <option key={curr} value={curr}>
//                     {curr}
//                   </option>
//                 ))}
//               </select>
//               <div className="absolute inset-y-0 right-4 flex items-center pointer-events-none">
//                 <svg
//                   className="w-4 h-4 text-[#72001A]"
//                   fill="currentColor"
//                   viewBox="0 0 20 20">
//                   <path
//                     fillRule="evenodd"
//                     d="M5.293 7.293a1 1 0 011.414 0L10 10.586l3.293-3.293a1 1 0 111.414 1.414l-4 4a1 1 0 01-1.414 0l-4-4a1 1 0 010-1.414z"
//                     clipRule="evenodd"
//                   />
//                 </svg>
//               </div>
//             </div>
//           </div>
//         )}

//         {/* Amount Input */}
//         <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-4">
//           <label className="font-bold text-base min-w-[200px]">Amount</label>
//           <input
//             type="number"
//             placeholder="Enter Amount"
//             value={amount}
//             onChange={(e) => setAmount(e.target.value)}
//             className="w-full flex-1 bg-white border border-gray-200 rounded-lg py-3 px-4 focus:outline-none focus:ring-2 focus:ring-[#72001A] shadow-sm md:text-base text-sm placeholder-gray-400"
//           />
//         </div>

//         {/* Interest Rate (Hidden on Exchange) */}
//         {calculatorType !== "Exchange" && (
//           <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-4">
//             <label className="font-bold text-base min-w-[200px]">
//               Interest Rate (%)
//             </label>
//             <input
//               type="number"
//               step="0.01"
//               placeholder="Enter Interest Rate"
//               value={interestRate}
//               onChange={(e) => setInterestRate(e.target.value)}
//               className="w-full flex-1 bg-white border border-gray-200 rounded-lg py-3 px-4 focus:outline-none focus:ring-2 focus:ring-[#72001A] shadow-sm md:text-base text-sm placeholder-gray-400"
//             />
//           </div>
//         )}

//         {/* Period Year (EMI Only) */}
//         {calculatorType === "EMI" && (
//           <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-4">
//             <label className="font-bold text-base min-w-[200px]">
//               Period (Year)
//             </label>
//             <input
//               type="number"
//               placeholder="Enter Period (Year)"
//               value={periodYears}
//               onChange={(e) => setPeriodYears(e.target.value)}
//               className="w-full flex-1 bg-white border border-gray-200 rounded-lg py-3 px-4 focus:outline-none focus:ring-2 focus:ring-[#72001A] shadow-sm md:text-base text-sm placeholder-gray-400"
//             />
//           </div>
//         )}

//         {/* Period Month (EMI Only) */}
//         {calculatorType === "EMI" && (
//           <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-4">
//             <label className="font-bold text-base min-w-[200px]">
//               Period (Month)
//             </label>
//             <input
//               type="number"
//               placeholder="Enter Period (Month)"
//               value={periodMonths}
//               onChange={(e) => setPeriodMonths(e.target.value)}
//               className="w-full flex-1 bg-white border border-gray-200 rounded-lg py-3 px-4 focus:outline-none focus:ring-2 focus:ring-[#72001A] shadow-sm md:text-base text-sm placeholder-gray-400"
//             />
//           </div>
//         )}

//         {/* Period Days (Fixed Deposit Only) */}
//         {calculatorType === "Fixed Deposit" && (
//           <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-4">
//             <label className="font-bold text-base min-w-[200px]">
//               Period (Days)
//             </label>
//             <input
//               type="number"
//               placeholder="Enter Period Day"
//               value={periodDays}
//               onChange={(e) => setPeriodDays(e.target.value)}
//               className="w-full flex-1 bg-white border border-gray-200 rounded-lg py-3 px-4 focus:outline-none focus:ring-2 focus:ring-[#72001A] shadow-sm text-sm md:text-base placeholder-gray-400"
//             />
//           </div>
//         )}

//         {/* Buttons */}
//         <div className="flex justify-end gap-3 pt-2">
//           <button
//             type="button"
//             onClick={handleReset}
//             className="px-8 py-2.5 border border-[#CCB59F] bg-[#FFF8ED] text-gray-800 font-medium rounded-lg hover:bg-[#F7EFE2] transition-colors shadow-sm min-w-[110px]">
//             Reset
//           </button>
//           <button
//             type="submit"
//             className="px-8 py-2.5 bg-[#72001A] text-white font-medium rounded-lg hover:bg-[#590014] transition-colors shadow-sm min-w-[110px]">
//             Calculate
//           </button>
//         </div>

//         {/* Outputs */}
//         <div className="space-y-4 pt-4">
//           {calculatorType === "Saving Calculator" && (
//             <ResultRow
//               label="Interest Per Month"
//               value={results["Interest Per Month"]}
//             />
//           )}

//           {calculatorType === "EMI" && (
//             <>
//               <ResultRow label="Monthly EMI" value={results["Monthly EMI"]} />
//               <ResultRow
//                 label="Total Interest"
//                 value={results["Total Interest"]}
//               />
//               <ResultRow
//                 label="Total Payment"
//                 value={results["Total Payment"]}
//               />
//             </>
//           )}

//           {calculatorType === "Loan" && (
//             <>
//               <ResultRow
//                 label="Total Interest"
//                 value={results["Total Interest"]}
//               />
//               <ResultRow
//                 label="Total Payment"
//                 value={results["Total Payment"]}
//               />
//             </>
//           )}

//           {calculatorType === "Exchange" && (
//             <>
//               <ResultRow label="Result" value={results["Result"]} />
//               <div className="text-right text-xs text-gray-700 font-medium pr-1 pt-1">
//                 This result is calculated by {formattedApiDate} data exchange
//                 rate.
//               </div>
//             </>
//           )}

//           {calculatorType === "Fixed Deposit" && (
//             <ResultRow
//               label="Interest Per Period"
//               value={results["Interest Per Period"]}
//             />
//           )}
//         </div>
//       </form>
//     </div>
//   );
// }

// function ResultRow({ label, value }) {
//   return (
//     <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-4">
//       <label className="font-bold text-base min-w-[200px]">{label}</label>
//       <div className="w-full flex-1 bg-white border border-[#D1A0A7] rounded-lg py-3 px-4 text-right shadow-sm font-medium tracking-wide">
//         {value || "---"}
//       </div>
//     </div>
//   );
// }

import React, { useState, useEffect } from "react";
import { useLoanCalculator } from "../../Hooks/useLoanCalculator";
import Label from "../shares/Label";

export default function Calculator() {
  const { data: apiRules = [], isLoading } = useLoanCalculator();
  const [calculatorType, setCalculatorType] = useState("EMI");

  // Inputs
  const [amount, setAmount] = useState("");
  const [interestRate, setInterestRate] = useState("");
  const [periodYears, setPeriodYears] = useState("");
  const [periodMonths, setPeriodMonths] = useState("");
  const [periodDays, setPeriodDays] = useState("");
  const [selectedTenor, setSelectedTenor] = useState("");
  const [fromCurrency, setFromCurrency] = useState("USD");
  const [toCurrency, setToCurrency] = useState("MMK");

  // Results
  const [results, setResults] = useState({});

  // Get active rule configurations
  const exchangeRule = apiRules.find((rule) => rule.rule_type === "Exchange");
  const emiRule = apiRules.find((rule) => rule.rule_type === "EMI");
  const fdRule = apiRules.find((rule) => rule.rule_type === "Fixed Deposit");

  // Set default values when switching calculator types
  useEffect(() => {
    setAmount("");
    setInterestRate("");
    setPeriodYears("");
    setPeriodMonths("");
    setPeriodDays("");
    setResults({});

    if (calculatorType === "EMI" && emiRule) {
      setAmount(emiRule.rules["Amount"] || "");
      setInterestRate(emiRule.rules["Interest Rate"] || "");
      setPeriodMonths(emiRule.rules["Period"] || "");
    } else if (calculatorType === "Fixed Deposit" && fdRule) {
      const defaultTenor =
        fdRule.rules?.eligibility?.allowed_tenors_months?.[0];
      if (defaultTenor) handleTenorChange(defaultTenor);
    }
  }, [calculatorType, apiRules]);

  const handleTenorChange = (tenor) => {
    setSelectedTenor(tenor);
    if (!fdRule) return;
    const tenors = fdRule.rules.eligibility.allowed_tenors_months;
    const rates = fdRule.rules.interest_rules.rates_by_tenor_months;
    const index = tenors.indexOf(Number(tenor));
    if (index !== -1) {
      setInterestRate((rates[index] * 100).toFixed(2)); // convert decimal to %
    }
  };
  const handleReset = () => {
    setAmount("");
    setInterestRate("");
    setPeriodYears("");
    setPeriodMonths("");
    setPeriodDays("");
    setSelectedTenor("");
    setFromCurrency("USD");
    setToCurrency("MMK");
    setResults({});
  };

  const handleCalculate = (e) => {
    e.preventDefault();
    const p = parseFloat(amount);
    const r = parseFloat(interestRate);

    const format = (num) =>
      num.toLocaleString(undefined, {
        minimumFractionDigits: 2,
        maximumFractionDigits: 2,
      });

    if (calculatorType === "Saving Calculator") {
      if (isNaN(p) || isNaN(r) || p <= 0 || r <= 0) return;
      const monthlyInt = (p * (r / 100)) / 12;
      setResults({ "Interest Per Month": format(monthlyInt) });
    } else if (calculatorType === "EMI") {
      const y = parseFloat(periodYears) || 0;
      const m = parseFloat(periodMonths) || 0;
      const totalMonths = y * 12 + m;
      if (isNaN(p) || isNaN(r) || p <= 0 || r <= 0 || totalMonths <= 0) return;

      const monthlyRate = r / 12 / 100;
      const emi =
        (p * monthlyRate * Math.pow(1 + monthlyRate, totalMonths)) /
        (Math.pow(1 + monthlyRate, totalMonths) - 1);
      const totalPay = emi * totalMonths;

      setResults({
        "Monthly EMI": format(emi),
        "Total Interest": format(totalPay - p),
        "Total Payment": format(totalPay),
      });
    } else if (calculatorType === "Exchange") {
      const inputAmt = parseFloat(amount);
      if (!fromCurrency || !toCurrency || isNaN(inputAmt) || inputAmt <= 0)
        return;
      if (!exchangeRule) return;

      const rates = exchangeRule.rules.rates;
      // Convert via Base Currency multiplier math
      const amountInBase =
        fromCurrency === "MMK" ? inputAmt : inputAmt * rates[fromCurrency];
      const converted =
        toCurrency === "MMK" ? amountInBase : amountInBase / rates[toCurrency];

      setResults({ Result: format(converted) });
    } else if (calculatorType === "Fixed Deposit") {
      const tenorMonths = parseFloat(selectedTenor);
      if (isNaN(p) || isNaN(r) || isNaN(tenorMonths) || p <= 0) return;

      const totalInterest = p * (r / 100) * (tenorMonths / 12);
      setResults({
        "Maturity Interest": format(totalInterest),
        "Total Return": format(p + totalInterest),
      });
    }
  };

  const currencyKeys = exchangeRule?.rules?.rates
    ? Object.keys(exchangeRule.rules.rates)
    : ["MMK", "THB", "USD", "EUR"];
  const formattedApiDate = exchangeRule?.rules?.date || "2026-06-25";

  if (isLoading) {
    return (
      <div className="min-h-screen bg-[#FFFBEA] flex items-center justify-center  text-gray-500">
        Loading configuration rules...
      </div>
    );
  }

  return (
    <div className="min-h-screen bg-[#FFFBEA] flex flex-col items-center justify-center p-6 text-[#2D2D2D] ">
      <div className="text-center mb-10">
        <h1 className="text-4xl font-bold mb-3 tracking-tight">Calculator</h1>
        <p className="text-gray-600 text-sm md:text-base lg:text-lg max-w-md mx-auto">
          Calculate loans, interest, and savings to make informed financial
          decisions.
        </p>
      </div>

      <form onSubmit={handleCalculate} className="w-full max-w-3xl space-y-6">
        {/* Calculator Type Selection */}
        <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-4">
          <Label labelText="Calculator Type" />
          <div className="relative flex-1 w-full">
            <select
              value={calculatorType}
              onChange={(e) => setCalculatorType(e.target.value)}
              className="w-full bg-white border border-gray-200 rounded-3xl py-3 px-4 appearance-none focus:outline-none focus:ring-2 focus:ring-[#72001A] shadow-sm text-sm md:text-base pr-10 font-medium">
              <option value="Saving Calculator">Saving Calculator</option>
              {apiRules.map((rule) => (
                <option key={rule.id} value={rule.rule_type}>
                  {rule.rule_type}
                </option>
              ))}
            </select>
          </div>
        </div>

        {/* Currency Controls */}
        {calculatorType === "Exchange" && (
          <>
            <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-4">
              <Label labelText="From Currency" />
              <select
                value={fromCurrency}
                onChange={(e) => setFromCurrency(e.target.value)}
                className="w-full flex-1 bg-white border border-gray-200 rounded-3xl py-3 px-4 shadow-sm text-sm md:text-base">
                {currencyKeys.map((curr) => (
                  <option key={curr} value={curr}>
                    {curr}
                  </option>
                ))}
              </select>
            </div>
            <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-4">
              <Label labelText="To Currency" />
              <select
                value={toCurrency}
                onChange={(e) => setToCurrency(e.target.value)}
                className="w-full flex-1 bg-white border border-gray-200 rounded-3xl py-3 px-4 shadow-sm text-sm md:text-base">
                {currencyKeys.map((curr) => (
                  <option key={curr} value={curr}>
                    {curr}
                  </option>
                ))}
              </select>
            </div>
          </>
        )}

        {/* Amount Input */}
        <div className="flex flex-col sm:flex-row sm:items-center rounded-3xl justify-between gap-4">
          <Label labelText="Amount" />
          <input
            type="number"
            placeholder="Enter Amount"
            value={amount}
            onChange={(e) => setAmount(e.target.value)}
            className="w-full flex-1 bg-white border border-gray-200 rounded-3xl py-3 px-4 shadow-sm md:text-base text-sm"
          />
        </div>

        {/* Fixed Deposit Tenor Selection */}
        {calculatorType === "Fixed Deposit" && fdRule && (
          <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-4">
            <Label labelText="Tenor (Months)" />
            <select
              value={selectedTenor}
              onChange={(e) => handleTenorChange(e.target.value)}
              className="w-full flex-1 bg-white border border-gray-200 rounded-3xl py-3 px-4 shadow-sm text-sm md:text-base">
              {fdRule.rules.eligibility.allowed_tenors_months.map((m) => (
                <option key={m} value={m}>
                  {m} Months
                </option>
              ))}
            </select>
          </div>
        )}

        {/* Interest Rate Input */}
        {calculatorType !== "Exchange" && (
          <div className="flex flex-col sm:flex-row sm:items-center  justify-between gap-4">
            <Label labelText="Interest Rate (%)" />
            <input
              type="number"
              step="0.01"
              placeholder="Enter Interest Rate"
              value={interestRate}
              readOnly={calculatorType === "Fixed Deposit"}
              onChange={(e) => setInterestRate(e.target.value)}
              className="w-full flex-1 bg-white border border-gray-200 rounded-3xl py-3 px-4 shadow-sm md:text-base text-sm disabled:bg-gray-100"
            />
          </div>
        )}

        {/* Period (EMI) */}
        {calculatorType === "EMI" && (
          <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-4">
            <Label labelText="Period (Month)" />
            <input
              type="number"
              placeholder="Enter Period (Month)"
              value={periodMonths}
              onChange={(e) => setPeriodMonths(e.target.value)}
              className="w-full flex-1 bg-white border border-gray-200 rounded-3xl py-3 px-4 shadow-sm md:text-base text-sm"
            />
          </div>
        )}

        {/* Form Action Buttons */}
        <div className="flex justify-end gap-3 pt-2">
          <button
            type="button"
            onClick={handleReset}
            className="px-8 py-2.5 border cursor-pointer border-[#CCB59F] bg-[#FFF8ED] text-gray-800 font-medium rounded-3xl hover:bg-[#F7EFE2] shadow-sm min-w-[110px]">
            Reset
          </button>
          <button
            type="submit"
            className="px-8 py-2.5 bg-[#72001A] cursor-pointer text-white font-medium rounded-3xl hover:bg-[#590014] shadow-sm min-w-[110px]">
            Calculate
          </button>
        </div>

        {/* Result Displays */}
        <div className="space-y-4 pt-4">
          {Object.entries(results).map(([label, val]) => (
            <ResultRow key={label} label={label} value={val} />
          ))}
          {calculatorType === "Exchange" && results["Result"] && (
            <div className="text-right text-xs text-gray-700 font-medium pr-1 pt-1">
              This result is calculated by {formattedApiDate} data exchange
              rate.
            </div>
          )}
        </div>
      </form>
    </div>
  );
}

function ResultRow({ label, value }) {
  return (
    <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-4">
      <label className="font-bold text-base min-w-[200px]">{label}</label>
      <div className="w-full flex-1 bg-white border border-[#D1A0A7] rounded-lg py-3 px-4 text-right shadow-sm font-medium tracking-wide">
        {value || "---"}
      </div>
    </div>
  );
}
