  import React, { useState, useEffect } from "react";

  // Mock Data structure representing what your API might return
  const MOCK_STATEMENTS = [
    { id: 1, title: "2015 – 2016", link: "#" },
    { id: 2, title: "2016 – 2017", link: "#" },
    { id: 3, title: "2017 – 2018", link: "#" },
    { id: 4, title: "2018 (31/March to 30/September )", link: "#" },
    { id: 5, title: "2018 – 2019", link: "#" },
    { id: 6, title: "2018 April- 2018 September Short Budget", link: "#" },
    { id: 7, title: "2019 – 2020", link: "#" },
    { id: 8, title: "2020 – 2021", link: "#" },
  ];

  export default function FinancialPositionSection() {
    // State ready for your API integration
    const [statements, setStatements] = useState([]);
    const [loading, setLoading] = useState(true);

    useEffect(() => {
      // Simulating an API call
      const fetchStatements = async () => {
        try {
          setLoading(true);
          // Replace this setTimeout with your real fetch/axios call:
          // const response = await fetch('https://api.yourdomain.com/statements');
          // const data = await response.json();
          // setStatements(data);

          setStatements(MOCK_STATEMENTS);
        } catch (error) {
          console.error("Error fetching financial statements:", error);
        } finally {
          setLoading(false);
        }
      };

      fetchStatements();
    }, []);

    if (loading) {
      return (
        <div className="text-center py-20 text-gray-500">
          Loading statements...
        </div>
      );
    }

    return (
      <section className=" py-16 px-4 sm:px-6 lg:px-8 min-h-screen">
        <div className="cusContainer mx-auto">
          {/* Section Heading */}
          <h2 className="text-center text-2xl font-bold text-black uppercase mb-16">
            Statement of Financial Position
          </h2>

          {/* Grid Container */}
          <div className="grid grid-cols-1 sm:grid-cols-2 md:grid-cols-3 lg:grid-cols-4 gap-x-6 gap-y-16">
            {statements.map((item) => (
              <div
                key={item.id}
                className="relative bg-white rounded-xl shadow-[0_10px_30px_rgba(0,0,0,0.1)] pt-12 pb-8 px-6 flex flex-col items-center justify-between border border-gray-100/50 text-center min-h-[220px] transform transition-colors duration-300 ease-in-out hover:-translate-y-0.5 hover:bg-dark-red group ">
                {/* Floating Circular Icon */}
                <div className="absolute -top-8 left-1/2 -translate-x-1/2 w-16 h-16 bg-black rounded-full flex items-center justify-center shadow-md">
                  {/* Clean SVG alternative to the document icon */}
                  <img
                    src="aboutImg/financialIcon.svg"
                    alt="icon"
                    className="p-4"
                  />
                </div>

                {/* Card Title */}
                <div className="flex-grow flex items-center justify-center">
                  <p className="text-dark-blue group-hover:text-white font-semibold text-lg leading-snug max-w-[180px]">
                    {item.title}
                  </p>
                </div>

                {/* Action Button */}
                <a
                  href={item.link}
                  className="mt-6 inline-block group-hover:bg-white group-hover:text-dark-red bg-[#800020] text-white text-xs font-medium py-2.5 px-6 rounded transition-colors duration-200">
                  View Statement
                </a>
              </div>
            ))}
          </div>
        </div>
      </section>
    );
  }
