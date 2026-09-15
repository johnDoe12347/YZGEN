import React from "react";
import PersonalPages from "./PersonalPages";
const termsData = {
  title: "Current Deposit Account",
  secondTitle: "Require Document",
};
const currentAccountList = [
  "Individual, Joint, Company, Societies, Club Association, Sole Proprietor, Partnership",
  "Bearer or Order cheque book",
  "Ks 2,000 per 25 pages cheque book with stamp duty",
  "Ks 10,000 initial deposit",
  "Ks 1,000 minimum balance",
];
const CurrentDepositAccount = () => {
  return (
    <div>
      <PersonalPages
        firstTitle="Current Deposit Account"
        aboutTitle="About Current Deposit Account"
        aboutText1="Our Current Deposit Account is designed to provide a secure,  convenient, and flexible banking experience for both individual and joint account holders. It enables customers to manage their daily financial transactions efficiently while enjoying reliable banking services tailored to their needs."
        aboutText2=" Individuals can open an account by submitting a completed
            application form, a copy of their NRC or Passport, and two
            guarantors/referrers. Joint accounts may be opened by two or more
            persons with the required documents, and withdrawal authorization
            instructions must be clearly specified, including the designated
            signatories for account transactions."
        listData={currentAccountList}
        termsData={termsData}
      />
    </div>
  );
};

export default CurrentDepositAccount;
