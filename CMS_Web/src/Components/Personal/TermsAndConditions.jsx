import React from "react";

const TermsAndConditions = ({ termsData }) => {
  return (
    <>
      <div className="cusContainer mx-auto px-4 sm:px-8 md:px-16 lg:px-40">
        <p className="text-xl font-bold pb-5">{aboutTitle}</p>
        <p className="indent-6 sm:indent-10 text-justify sm:text-left">
          {aboutText1}
        </p>
        <p className="indent-6 sm:indent-10 text-justify sm:text-left mt-4">
          {aboutText2}
        </p>
      </div>
      {/* Term and conditions */}
      <div className="min-h-screen p-4 sm:p-8 lg:p-16  s text-gray-800">
        <div className="relative cusContainer mx-auto w-full my-8">
          <div className="bg-dark-red text-white p-8 md:p-12 w-full   lg:w-[30%] lg:absolute lg:top-[-30px] lg:bottom-[-30px] lg:left-10   shadow-xl z-10 flex flex-col justify-between">
            <div>
              <span className="text-yellow-100 text-xs font-semibold tracking-wider uppercase block mb-6">
                {termsData?.title}
              </span>
              <h2 className="text-3xl md:text-4xl font-light mb-8 leading-tight">
                {termsData?.secondTitle}
              </h2>

              {/* Individual Account */}
              <div className="mb-8">
                <h3 className="text-sm font-bold tracking-wide mb-4 text-white">
                  Opening an Individual Account
                </h3>
                <ul className="list-disc pl-5 space-y-2 text-xs md:text-sm text-gray-200">
                  <li>Complete application form with signature</li>
                  <li>Copy of NRC/Passport</li>
                  <li>2 Guarantors/Referrers</li>
                </ul>
              </div>

              {/* Joint Account */}
              <div>
                <h3 className="text-sm font-bold tracking-wide mb-4 text-white">
                  Opening a Joint Account (More than one account holder)
                </h3>
                <ul className="list-disc pl-5 space-y-2 text-xs md:text-sm text-gray-200">
                  <li>Two (or) more persons can open a joint account</li>
                  <li>Complete application form with signature</li>
                  <li>Copy of NRC/Passport</li>
                  <li>2 Guarantors/Referrers</li>
                  <li>
                    For withdrawal, please mention clearly names and number of
                    persons who will be designated to sign (Either one person (E
                    Or S) or two persons out of three person joint account or
                    two persons out of two person joint account)
                  </li>
                </ul>
              </div>
            </div>
          </div>

          {/* Right Column: Terms & Conditions
          Changed md:pl-[42%] to lg:pl-[42%] so the text clears the sidebar ONLY when the sidebar becomes absolute.
          Changed md:text-center to lg:text-center.
        */}
          <div className="bg-white p-8 md:p-12 pt-12 lg:pt-16 w-full lg:pl-[42%] shadow-md flex flex-col justify-start">
            <h1 className="text-3xl md:text-4xl font-extrabold text-black mb-8 md:mb-12 lg:text-center">
              Terms & Conditions
            </h1>

            <div className="space-y-8 text-sm md:text-base leading-relaxed text-gray-800">
              {/* Withdrawal Section */}
              <div>
                <h3 className="font-bold text-black mb-3 text-base">
                  Withdrawal with Cheque
                </h3>
                <ul className="list-disc pl-5 space-y-4 text-gray-800">
                  <li>
                    Withdrawal can be done by using a cheque. If there is any
                    amendment on the cheque, the account holder has to sign to
                    acknowledge the amendment. For personal current account, the
                    account holder can withdraw any time by himself or herself.
                    Co-sharing accounts with more than one account holder can
                    withdraw with any one of the holders' signatures.
                  </li>
                  <li>
                    For business current account, person who has the Power of
                    Attorney approved by Board of Directors' resolutions can
                    withdraw.
                  </li>
                  <li>
                    No limitation on amount and number of withdrawals. Debit
                    authority can be activated when there is not enough money in
                    the current account. The current account can be connected
                    with savings account and transfer the money internally.
                  </li>
                </ul>
              </div>

              {/* Closing Section */}
              <div>
                <h3 className="font-bold text-black mb-3 text-base">
                  Closing the Account
                </h3>
                <ul className="list-disc pl-5 space-y-4 text-gray-800">
                  <li>
                    The current deposit account can easily be closed at the
                    branch where the account was opened by the account holder.
                  </li>
                  <li>Unused Cheque must be resubmitted.</li>
                </ul>
              </div>
            </div>
          </div>
        </div>
      </div>
    </>
  );
};

export default TermsAndConditions;
