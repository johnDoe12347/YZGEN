import React from "react";
import MobileAppPromo from "./MobileAppPromo";
import AppFeaturesGrid from "./AppFeaturesGrid";
import AccountOpeningSteps from "./AccountOpeningSteps";
import ProductsAndServices from "./ProductsAndServices";
import CardManagementPresentation from "./CardManagementPresentation";
import SendReceiveMoneySection from "../Components/Templates/SendReceiveMoneySection";

const SmartBanking = () => {
  return (
    <>
      <MobileAppPromo />
      <AppFeaturesGrid />
      <AccountOpeningSteps />
      <ProductsAndServices />
      <CardManagementPresentation />
      <SendReceiveMoneySection />
    </>
  );
};

export default SmartBanking;
