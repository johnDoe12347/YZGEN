import { createBrowserRouter, RouterProvider } from "react-router-dom";

import Login from "./pages/Login";
import Dashboard from "./pages/Dashboard";
import Department from "./pages/Department";
import ProtectedRoute from "./components/ProtectedRoute";
import Menu from "./pages/Menu";
import MenuItem from "./pages/MenuItem";
import User from "./pages/User";
import Profile from "./pages/Profile";
import Page from "./pages/Page";
import Banner from "./pages/Banner";
import RegionState from "./pages/RegionState";
import Distinct from "./pages/Distinct";
import Category from "./pages/Category";
import Post from "./pages/Post";
import Township from "./pages/Township";
import City from "./pages/City";
import Branch from "./pages/Branch";
import JobCareer from "./pages/JobCareer";
import Role from "./pages/Role";
import Comment from "./pages/Comment";
import UserRole from "./pages/UserRole";
import Inquiry from "./pages/Inquiry";
import JobApplicant from "./pages/JobApplicant";
import FormSchema from "./pages/FormSchema";
import FormSubmission from "./pages/FormSubmission";
import FormField from "./pages/FormField";
import FormSubmissionAttachment from "./pages/FormSubmissionAttachment";
import FormSubmissionStatusLog from "./pages/FormSubmissionStatusLog";
import Document from "./pages/Document";
import PermissionRole from "./pages/PermissionRole";
import LoanCalculatorRule from "./pages/LoanCalculatorRule";
import "./App.css";
import Benefit from "./pages/Benefit";
import FaqPage from "./pages/Faq";
import Bod from "./pages/Bod";


const router = createBrowserRouter([
  {
    path: "/login",
    element: <Login />,
  },

  {
    path: "/",
    element: <Login />,
  },

  {
    path: "/profile",
    element: (
      <ProtectedRoute>
        <Profile />
      </ProtectedRoute>
    ),
  },

  {
    path: "/dashboard",
    element: (
      <ProtectedRoute>
        <Dashboard />
      </ProtectedRoute>
    ),
  },

  {
    path: "/department",
    element: (
      <ProtectedRoute>
        <Department />
      </ProtectedRoute>
    ),
  },

  {
    path: "/regionstate",
    element: (
      <ProtectedRoute>
        <RegionState />
      </ProtectedRoute>
    ),
  },

  {
    path: "/distinct",
    element: (
      <ProtectedRoute>
        <Distinct />
      </ProtectedRoute>
    ),
  },

  {
    path: "/township",
    element: (
      <ProtectedRoute>
        <Township />
      </ProtectedRoute>
    ),
  },

    {
    path: "/city",
    element: (
      <ProtectedRoute>
        <City />
      </ProtectedRoute>
    ),
  },

{
  path: "/menu-item",
  element: (
    <ProtectedRoute>
      <MenuItem />
    </ProtectedRoute>
  ),
},

  {
  path: "/menu",
  element: (
    <ProtectedRoute>
      <Menu />
    </ProtectedRoute>
  ),
},

  {
    path: "/user",
    element: (
      <ProtectedRoute>
        <User />
      </ProtectedRoute>
    ),
  },

   {
    path: "/permission-role",
    element: (
      <ProtectedRoute>
        <PermissionRole />
      </ProtectedRoute>
    ),
  },

     {
    path: "/loan-calculator-rule",
    element: (
      <ProtectedRoute>
        <LoanCalculatorRule />
      </ProtectedRoute>
    ),
  },
  
  {
    path: "/page",
    element: (
      <ProtectedRoute>
        <Page />
      </ProtectedRoute>
    ),
  },

  {
    path: "/banner",
    element: (
      <ProtectedRoute>
        <Banner />
      </ProtectedRoute>
    ),
  },

  {
    path: "/branch",
    element: (
      <ProtectedRoute>
        <Branch />
      </ProtectedRoute>
    ),
  },

   {
    path: "/bod",
    element: (
      <ProtectedRoute>
        <Bod />
      </ProtectedRoute>
    ),
  },

  {
    path: "/document",
    element: (
      <ProtectedRoute>
        <Document />
      </ProtectedRoute>
    ),
  },

  {
    path: "/faq",
    element: (
      <ProtectedRoute>
        <FaqPage />
      </ProtectedRoute>
    ),
  },

  {
    path: "/benefit",
    element: (
      <ProtectedRoute>
        <Benefit />
      </ProtectedRoute>
    ),
  },

    {
    path: "/jobcareer",
    element: (
      <ProtectedRoute>
        <JobCareer />
      </ProtectedRoute>
    ),
  },

  {
    path: "/role",
    element: (
      <ProtectedRoute>
        <Role />
      </ProtectedRoute>
    ),
  },

    {
    path: "/category",
    element: (
      <ProtectedRoute>
        <Category />
      </ProtectedRoute>
    ),
  },

    {
    path: "/post",
    element: (
      <ProtectedRoute>
        <Post />
      </ProtectedRoute>
    ),
  },

   {
    path: "/comment",
    element: (
      <ProtectedRoute>
        <Comment />
      </ProtectedRoute>
    ),
  },

    {
    path: "/user-role",
    element: (
      <ProtectedRoute>
        <UserRole />
      </ProtectedRoute>
    ),
  },

    {
    path: "/inquiry",
    element: (
      <ProtectedRoute>
        <Inquiry />
      </ProtectedRoute>
    ),
  },

    {
    path: "/job-applicant",
    element: (
      <ProtectedRoute>
        <JobApplicant />
      </ProtectedRoute>
    ),
  },

   {
    path: "/formschema",
    element: (
      <ProtectedRoute>
        <FormSchema />
      </ProtectedRoute>
    ),
  },

   {
    path: "/formsubmission",
    element: (
      <ProtectedRoute>
        <FormSubmission />
      </ProtectedRoute>
    ),
  },

   {
    path: "/formfield",
    element: (
      <ProtectedRoute>
        <FormField />
      </ProtectedRoute>
    ),
  },

   {
    path: "/formsubmissionattachment",
    element: (
      <ProtectedRoute>
        <FormSubmissionAttachment />
      </ProtectedRoute>
    ),
  },

  {
    path: "/form-submission-status-log",
    element: (
      <ProtectedRoute>
        <FormSubmissionStatusLog />
      </ProtectedRoute>
    ),
  },

  {
    path: "*",
    element: <div>Page Not Found</div>,
  },
]);

function App() {
  return <RouterProvider router={router} />;
}

export default App;