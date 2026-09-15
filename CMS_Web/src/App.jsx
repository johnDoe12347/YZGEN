// src/App.jsx
import React from "react";
import "./App.css";
import {
  createBrowserRouter,
  Navigate,
  RouterProvider,
} from "react-router-dom";
import Layout from "./Layout";
import AccountService from "./pages/AccountService";
import PromotionDetail from "./Components/HomePage/Promotion/PromotionDetail";
import AnnouncementDetail from "./Components/HomePage/Announcement/AnnouncementDetail";
import { DynamicPage } from "./pages/DynamicPage";
import TemplateNo16 from "./Components/Templates/TemplateNo16";
import CategoryGridPage from "./pages/CategoryGridPage";
import TemplateNo29 from "./Components/Templates/TemplateNo29";
import CareersPage from "./Components/CareersPage";
import PnbDigi from "./Components/HomePage/TemplateNo31";
import Loan from "./pages/Loan";
import SmartBanking from "./pages/SmartBanking";
import JobDetailView from "./Components/Career/JobDetailView";
import Branch from "./pages/Branch";
import { PreviewPage } from "./pages/PreviewPage";
import FinancialCalculator from "./Components/Calculator/Calculator";
import EMICalculator from "./Components/Calculator/EMICalculator";
import Calculator from "./Components/Calculator/Calculator";
import InternetBanking from "./pages/InternetBanking";
import { ContactUs } from "./pages/ContactUs";
import LoanFormSubmission from "./pages/LoanFormSubmission";
import PageNotFound from "./pages/PageNotFound";
import TradeFinance from "./pages/TradeFinance";

function App() {
  const router = React.useMemo(() => {
    return createBrowserRouter([
      {
        path: "/",
        element: <Layout />,
        children: [
          { path: "/", element: <Navigate to="/home" replace /> },
          {
            path: "/template/preview/menu_item_id/:menuItemId",
            element: <DynamicPage />,
          },
          { path: "/envconfig/env.json", element: <PageNotFound /> },
          // 1. Core / Hardcoded Utility Layouts (Keep these active!)
          { path: "/account-service", element: <AccountService /> },
          { path: "/tradefinance", element: <TradeFinance /> },
          { path: "/loans", element: <Loan /> },
          { path: "/post-detail/:id", element: <AnnouncementDetail /> },
          { path: "/applyJob/:id", element: <JobDetailView /> },
          { path: "/jobcareers", element: <CareersPage /> },
          { path: "/branch", element: <Branch /> },
          { path: "/calculator", element: <Calculator /> },
          { path: "/contact", element: <ContactUs /> },
          { path: "/loan-form", element: <LoanFormSubmission /> },

          {
            path: "/explore-more/:categorySlug",
            element: <CategoryGridPage />,
          },
          { path: "/:parentSlug/:childSlug", element: <DynamicPage /> },
          { path: "/:slug", element: <DynamicPage /> },
          { path: "*", element: <PageNotFound /> },
        ],
      },
    ]);
  }, []);

  return <RouterProvider router={router} />;
}

export default App;
