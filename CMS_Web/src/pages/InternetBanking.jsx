import React from "react";
import OrientalPayBanner from "../Components/InternetBanking/OrientalPayBanner";
import OrientalPayInfoSection from "../Components/InternetBanking/OrientalPayInfoSection";
import WalletFeature from "../Components/InternetBanking/WalletFeature";
import AccountOpeningSteps from "./AccountOpeningSteps";
import ProductsAndServices from "./ProductsAndServices";
import SendReceiveMoneySection from "../Components/Templates/SendReceiveMoneySection";

const InternetBanking = () => {
  return (
    <div className="bg-nude">
      <OrientalPayBanner />
      <OrientalPayInfoSection />
      <WalletFeature />
      <AccountOpeningSteps />
      <ProductsAndServices />
      <SendReceiveMoneySection />
    </div>
  );
};

export default InternetBanking;
