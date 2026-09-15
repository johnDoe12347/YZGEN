import React from "react";

export default function MobileAppPromo() {
  const features = [
    "Instant transactions",
    "Payments worldwide",
    "Saving accounts",
    "100% mobile banking",
  ];

  return (
    <section className="bg-nude py-12 px-4 md:px-8  s">
      <div className="cusContainer mx-auto">
        {/* Main Maroon Container Card */}
        <div className="bg-dark-red rounded-2xl p-8 md:p-12 lg:p-16 text-white grid grid-cols-1 lg:grid-cols-12 gap-12 items-center overflow-hidden relative min-h-[480px]">
          {/* Left Side Content Column */}
          <div className="lg:col-span-7 flex flex-col justify-center space-y-6 z-10">
            <h2 className="text-3xl md:text-4xl lg:text-5xl font-bold tracking-tight leading-tight">
              One app.
              <br />
              One banking.
            </h2>

            <p className="text-sm md:text-base text-white/80 max-w-lg leading-relaxed font-light">
              Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do
              eiusmod tempor incididunt ut labore et dolore magna.
            </p>

            {/* Features Checkbox Grid */}
            <div className="grid grid-cols-1 sm:grid-cols-2 gap-4 pt-2">
              {features.map((feature, idx) => (
                <div key={idx} className="flex items-center space-x-3">
                  {/* Yellow Check Icon */}
                  <div className="flex-shrink-0 w-5 h-5 bg-[#E6B022] rounded-full flex items-center justify-center">
                    <svg
                      className="w-3 h-3 text-[#7A0016] font-bold"
                      fill="none"
                      stroke="currentColor"
                      strokeWidth="3"
                      viewBox="0 0 24 24">
                      <path
                        strokeLinecap="round"
                        strokeLinejoin="round"
                        d="M5 13l4 4L19 7"
                      />
                    </svg>
                  </div>
                  <span className="text-sm font-medium tracking-wide text-white/90">
                    {feature}
                  </span>
                </div>
              ))}
            </div>

            {/* App Badges Container */}
            <div className="flex flex-wrap gap-4 pt-6">
              {/* Fake App Store Button */}
              <img src="/smartBankingImg/appStore.svg" alt="app store" />

              {/* Fake Google Play Button */}
              <img src="/smartBankingImg/googleStore.svg" alt="" />
            </div>
          </div>

          {/* Right Side Mockup Phone Column */}
          <div className="lg:col-span-5 flex justify-center lg:justify-end relative  mt-6 lg:mt-0 z-10">
            {/* Phone Shell */}
            {/* <div className="w-[260px] h-[480px] lg:h-[540px] bg-black rounded-[40px] p-2.5 shadow-2xl border-4 border-zinc-800 flex flex-col absolute top-0 lg:top-4 overflow-hidden"> */}
            <img
              src="/smartBankingImg/phone.png"
              alt="Smart Banking Img"
              className="border-5 border-black rounded-[40px] translate-y-25"
            />
            {/* </div> */}
          </div>
        </div>
      </div>
    </section>
  );
}
