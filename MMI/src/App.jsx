import { createBrowserRouter, RouterProvider } from "react-router-dom";
import "./App.css";
import Layout from "./Layout";
import Home from "./pages/Home";
import AboutUs from "./pages/AboutUs";
import ContactUs from "./pages/ContactUs";
import Recruit from "./components/Recruit/Recruit";
import Application from "./components/Recruit/Application";
import ZappCashier from "./components/ZappCashier/ZappCashier";
// import Operating from "./components/OperatingAndMaintenance/Operating";
import MMIPOSSolution from "./components/MMIPOSSolution/MMIPOSSolution";
import ZappPartner from "./components/ZappPartner/ZappPartner";
import Shops from "./components/HomeSection/Shops";
import Activity from "./components/Activities/Activity";
import PostDetails from "./components/Activities/PostDetails";
import NotFound from "./pages/NotFound";

function App() {
  const router = createBrowserRouter([
    {
      path: "/",
      element: <Layout />,
      errorElement: <NotFound />,
      children: [
        { index: true, element: <Home /> },
        { path: "/about-us", element: <AboutUs /> },
        { path: "/contact-us", element: <ContactUs /> },
        { path: "/zapp-partner", element: <ZappPartner /> },
        { path: "/vacancy", element: <Recruit /> },
        { path: "/application", element: <Application /> },
        { path: "/zapp-cashier", element: <ZappCashier /> },
        { path: "/mmi-pos-solution", element: <MMIPOSSolution /> },
        { path: "/shops", element: <Shops /> },
        { path: "/activities", element: <Activity /> },
        { path: "/activity/detail", element: <PostDetails /> },
        { path: "*", element: <NotFound /> },
      ],
    },
  ]);
  return (
    <>
      <RouterProvider router={router} />
    </>
  );
}

export default App;
