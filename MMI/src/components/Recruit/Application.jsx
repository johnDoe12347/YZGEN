import React, { useState, useEffect } from "react";
import Banner from "../Banner";
import { IoMdArrowRoundBack } from "react-icons/io";
import { IoLogoFacebook, IoLogoLinkedin, IoLogoTwitter } from "react-icons/io5";
import { useNavigate, useLocation } from "react-router-dom";
import emailjs from "@emailjs/browser";
import { useJobApplicationData } from "../../store/useApplicationData";
import { useTranslation } from "react-i18next";
import Loading from "../Loading";
import { getDriveImageUrl } from "../../constants/getDriveImageUrl";

const CLIENT_ID = import.meta.env.VITE_CLIENT_ID; //from google cloud console client id
const API_KEY = import.meta.env.VITE_API_KEY; // from google cloud console api key
const SCOPES = import.meta.env.VITE_SCOPES;
const FOLDER_ID = import.meta.env.VITE_FOLDER_ID; // JobApplication's drive folder id

export default function Application() {
  const [formData, setFormData] = useState({
    fullName: "",
    email: "",
    contactNumber: "",
    coverLetter: "",
  });
  const [selectedFile, setSelectedFile] = useState(null);
  const [fileName, setFileName] = useState("");
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [submitStatus, setSubmitStatus] = useState(null);
  const [accessToken, setAccessToken] = useState(null);
  const { i18n } = useTranslation();
  const navigate = useNavigate();
  const location = useLocation();
  const rawJobRef = location.state?.jobRef || "#REF-SALE-01";
  const jobDetails = useJobApplicationData((state) => state.jobDetails);
  const bannerItem = useJobApplicationData((state) => state.bannerItem);
  const isLoading = useJobApplicationData((state) => state.isLoading);
  const error = useJobApplicationData((state) => state.error);
  const { fetchJobApplicationData } = useJobApplicationData(
    (state) => state.actions,
  );
  useEffect(() => {
    fetchJobApplicationData(i18n.language, rawJobRef);
  }, [i18n.language, rawJobRef, fetchJobApplicationData]);

  const handleInputChange = (e) => {
    const { name, value } = e.target;
    setFormData((prev) => ({ ...prev, [name]: value }));
  };

  const handleFileChange = (e) => {
    if (e.target.files.length > 0) {
      const file = e.target.files[0];
      setSelectedFile(file);
      setFileName(file.name);
    }
  };

  const handleGoogleAuth = () => {
    return new Promise((resolve, reject) => {
      if (accessToken) {
        resolve(accessToken);
        return;
      }

      try {
        const client = window.google.accounts.oauth2.initTokenClient({
          client_id: CLIENT_ID,
          scope: SCOPES,
          callback: (tokenResponse) => {
            if (tokenResponse.error) {
              reject(tokenResponse);
            }
            setAccessToken(tokenResponse.access_token);
            resolve(tokenResponse.access_token);
          },
        });
        client.requestAccessToken();
      } catch (err) {
        reject(
          new Error(
            "Google Identity Services script not loaded. Did you add the script tag?",
          ),
        );
      }
    });
  };

  const uploadToGoogleDrive = async (file, token) => {
    const metadata = {
      name: file.name,
      mimeType: file.type || "text/plain",
      parents: [FOLDER_ID],
    };

    const form = new FormData();
    form.append(
      "metadata",
      new Blob([JSON.stringify(metadata)], { type: "application/json" }),
    );
    form.append("file", file);

    const response = await fetch(
      "https://www.googleapis.com/upload/drive/v3/files?uploadType=multipart&fields=id,webViewLink",
      {
        method: "POST",
        headers: {
          Authorization: `Bearer ${token}`,
        },
        body: form,
      },
    );

    if (!response.ok) {
      const errRes = await response.json();
      throw new Error(
        errRes.error?.message || "Failed uploading file to Drive.",
      );
    }

    const fileData = await response.json();

    await fetch(
      `https://www.googleapis.com/drive/v3/files/${fileData.id}/permissions?key=${API_KEY}`,
      {
        method: "POST",
        headers: {
          Authorization: `Bearer ${token}`,
          "Content-Type": "application/json",
        },
        body: JSON.stringify({
          role: "reader",
          type: "anyone",
        }),
      },
    );

    return fileData.webViewLink;
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    setIsSubmitting(true);
    setSubmitStatus(null);

    let driveUrl = "No file uploaded";

    try {
      if (selectedFile) {
        setSubmitStatus({
          success: true,
          message: "Authenticating with Google...",
        });
        const token = await handleGoogleAuth();

        setSubmitStatus({
          success: true,
          message: "Uploading document directly to Google Drive...",
        });
        driveUrl = await uploadToGoogleDrive(selectedFile, token);
      }

      setSubmitStatus({
        success: true,
        message: "Sending your application...",
      });

      const templateParams = {
        fullName: formData.fullName,
        email: formData.email,
        contactNumber: formData.contactNumber,
        filePublicUrl: driveUrl,
        coverLetter: formData.coverLetter,
        jobTitle: jobDetails?.title || "Unknown Position",
        jobRef: rawJobRef,
      };

      const SERVICE_ID = import.meta.env.VITE_SERVICE_ID;
      const TEMPLATE_ID = import.meta.env.VITE_TEMPLATE_ID_JP;
      const PUBLIC_KEY = import.meta.env.VITE_PUBLIC_KEY;

      await emailjs.send(SERVICE_ID, TEMPLATE_ID, templateParams, PUBLIC_KEY);

      setSubmitStatus({
        success: true,
        message: "Application and file uploaded successfully!",
      });

      setFormData({
        fullName: "",
        email: "",
        contactNumber: "",
        coverLetter: "",
      });
      setSelectedFile(null);
      setFileName("");
    } catch (err) {
      console.error(err);
      setSubmitStatus({
        success: false,
        message: err.message || "Something went wrong. Please try again.",
      });
    } finally {
      setIsSubmitting(false);
    }
  };

  // Helper logic to return matching brand icons for social links dynamically
  // const getSocialIcon = (url) => {
  //   const lowerUrl = url.toLowerCase();
  //   if (lowerUrl.includes("facebook")) return <IoLogoFacebook />;
  //   if (lowerUrl.includes("linkedin")) return <IoLogoLinkedin />;
  //   if (lowerUrl.includes("twitter") || lowerUrl.includes("x.com"))
  //     return <IoLogoTwitter />;
  //   return null;
  // };

  if (isLoading) {
    return <Loading />;
  }
  if (error) {
    return (
      <div className="text-center py-24 text-red-500 font-medium bg-[#f8faff] min-h-screen">
        Error loading application data: {error}
      </div>
    );
  }

  return (
    <>
      <Banner
        text={bannerItem?.Title || "Job Application"}
        longtext={bannerItem?.Text}
        img={
          bannerItem?.Img
            ? getDriveImageUrl(bannerItem.Img)
            : "/ZappPartnerImg/serviceBannerBg.png"
        }
      />
      <div className="bg-[#f8faff] min-h-screen py-10 px-4 sm:px-6 lg:px-8 font-sans text-gray-800">
        <div className="cusContainer mx-auto">
          <button
            className="mb-8 flex items-center gap-8 justify-between bg-gradient-to-t from-purple-200 to-purple-300 text-white font-medium px-10 py-4 hover:opacity-95 active:scale-98 transition-all cursor-pointer"
            onClick={() => navigate(-1)}>
            <IoMdArrowRoundBack className="text-2xl -ml-2" />
            <p>Back</p>
          </button>

          {jobDetails && (
            <div className="flex flex-col md:flex-row gap-20 items-start">
              {/* LEFT SIDEBAR PANEL */}
              <div className="w-full md:w-1/3 flex flex-col gap-8">
                <div className="bg-white rounded-md px-6 py-10 border border-gray-100 shadow-sm">
                  <h4 className="text-gray-900 font-bold text-xl mb-1">
                    Reference
                  </h4>
                  <p className="text-gray-700 font-mono text-sm">
                    {jobDetails.ref}
                  </p>
                </div>

                {jobDetails.requiredSkills.length > 0 && (
                  <div>
                    <h4 className="text-[#1e2a4a] font-bold text-lg mb-3">
                      Required Skills
                    </h4>
                    <div className="flex flex-wrap gap-3">
                      {jobDetails.requiredSkills.map((skill, index) => (
                        <span
                          key={index}
                          className="text-[#5d57e2] bg-purple-50 px-3 py-1.5 rounded-md text-sm font-medium">
                          {skill}
                        </span>
                      ))}
                    </div>
                  </div>
                )}

                {/* FIXED: Dynamic context binding for contacts row lists instead of hardcoded strings */}
                {jobDetails.contacts.length > 0 && (
                  <div>
                    <h4 className="text-[#1e2a4a] font-bold text-lg mb-3">
                      Contact Links
                    </h4>
                    <div className="flex flex-col gap-2 max-w-xs">
                      {jobDetails.contacts.map((item, index) => (
                        <a
                          href={
                            item.url.startsWith("http")
                              ? item.url
                              : `https://${item.url}`
                          }
                          target="_blank"
                          rel="noreferrer"
                          key={index}
                          className="flex items-center gap-3 bg-white border border-[#5d57e2] hover:bg-purple-50 text-xs px-4 py-2.5 w-full transition-colors rounded-md shadow-2xs">
                          <span className="text-xl text-[#5d57e2]">
                            {item.icon ? (
                              <img
                                src={getDriveImageUrl(item.icon)}
                                alt={item.name}
                                className="w-6 h-6"
                              />
                            ) : (
                              <IoLogoFacebook className="w-6 h-6" />
                            )}
                          </span>
                          <span className="text-sm text-[#5d57e2] truncate font-medium">
                            {item.name}
                          </span>
                        </a>
                      ))}
                    </div>
                  </div>
                )}
              </div>

              {/* RIGHT FORM PANEL */}
              <div className="w-full md:w-2/3">
                <h1 className="text-gray-900 font-extrabold text-3xl md:text-4xl tracking-wide">
                  {jobDetails.title}
                </h1>
                <p className="text-gray-700 font-semibold text-sm mt-3 tracking-wide">
                  {jobDetails.companyMeta}
                </p>

                <div className="mt-6 space-y-6 text-gray-700 text-sm md:text-base leading-relaxed">
                  {jobDetails.description && (
                    <div>
                      <h3 className="text-[#1e2a4a] font-bold text-xl mb-2">
                        Description
                      </h3>
                      <p className="text-gray-600 text-sm md:text-base">
                        {jobDetails.description}
                      </p>
                    </div>
                  )}

                  {/* Dynamic Responsibilities */}
                  {jobDetails.responsibilities.length > 0 && (
                    <div>
                      <h4 className="text-gray-900 font-bold text-xl mb-2">
                        Key Responsibilities
                      </h4>
                      <ul className="list-disc pl-5 space-y-1.5 text-gray-600 text-sm md:text-base">
                        {jobDetails.responsibilities.map((resp, i) => (
                          <li key={i}>{resp}</li>
                        ))}
                      </ul>
                    </div>
                  )}

                  {/* Dynamic Requirements */}
                  {jobDetails.requirements.length > 0 && (
                    <div>
                      <h4 className="text-gray-900 font-bold text-xl mb-2">
                        Requirements
                      </h4>
                      <ul className="list-disc pl-5 space-y-1.5 text-gray-600 text-sm md:text-base">
                        {jobDetails.requirements.map((req, i) => (
                          <li key={i}>{req}</li>
                        ))}
                      </ul>
                    </div>
                  )}
                </div>

                <form
                  onSubmit={handleSubmit}
                  className="space-y-6 mt-10 bg-white p-6 md:p-8 rounded-lg border border-gray-100 shadow-xs">
                  <h3 className="text-[#1e2a4a] font-bold text-2xl mb-4">
                    Apply For This Role
                  </h3>

                  {submitStatus && (
                    <div
                      className={`p-4 rounded-lg text-sm font-medium ${
                        submitStatus.success
                          ? "bg-green-50 text-green-800 border border-green-200"
                          : "bg-red-50 text-red-800 border border-red-200"
                      }`}>
                      {submitStatus.message}
                    </div>
                  )}

                  <div>
                    <label className="block text-gray-600 text-sm font-medium mb-2">
                      Full Name
                    </label>
                    <input
                      type="text"
                      name="fullName"
                      value={formData.fullName}
                      onChange={handleInputChange}
                      required
                      className="w-full bg-white border border-gray-200 rounded-lg p-3 outline-none focus:border-purple-400 focus:ring-1 focus:ring-purple-400 transition-all shadow-2xs"
                    />
                  </div>

                  <div>
                    <label className="block text-gray-600 text-sm font-medium mb-2">
                      Email
                    </label>
                    <input
                      type="type"
                      name="email"
                      value={formData.email}
                      onChange={handleInputChange}
                      required
                      className="w-full bg-white border border-gray-200 rounded-lg p-3 outline-none focus:border-purple-400 focus:ring-1 focus:ring-purple-400 transition-all shadow-2xs"
                    />
                  </div>

                  <div>
                    <label className="block text-gray-600 text-sm font-medium mb-2">
                      Contact Number
                    </label>
                    <input
                      type="tel"
                      name="contactNumber"
                      value={formData.contactNumber}
                      onChange={handleInputChange}
                      required
                      className="w-full bg-white border border-gray-200 rounded-lg p-3 outline-none focus:border-purple-400 focus:ring-1 focus:ring-purple-400 transition-all shadow-2xs"
                    />
                  </div>

                  <div>
                    <label className="block text-gray-600 text-sm font-medium mb-2">
                      Resume Document
                    </label>
                    <div className="w-full bg-white border border-gray-200 rounded-lg p-2 flex items-center shadow-2xs gap-3">
                      <label className="cursor-pointer bg-gray-100 border border-gray-300 text-gray-700 text-xs font-semibold px-4 py-2.5 rounded hover:bg-gray-200 transition-colors">
                        Choose File
                        <input
                          type="file"
                          accept=".pdf,.doc,.docx"
                          onChange={handleFileChange}
                          className="hidden"
                          required
                        />
                      </label>
                      <span className="text-gray-500 text-xs truncate">
                        {fileName || "No file selected"}
                      </span>
                    </div>
                  </div>

                  <div>
                    <label className="block text-gray-600 text-sm font-medium mb-2">
                      Cover Letter
                    </label>
                    <textarea
                      name="coverLetter"
                      value={formData.coverLetter}
                      onChange={handleInputChange}
                      rows={6}
                      className="w-full bg-white border border-gray-200 rounded-lg p-3 outline-none focus:border-purple-400 focus:ring-1 focus:ring-purple-400 transition-all shadow-2xs resize-y"
                    />
                  </div>

                  <button
                    type="submit"
                    disabled={isSubmitting}
                    className={`w-full sm:w-auto flex items-center justify-center gap-2 bg-gradient-to-r from-[#ba68c8] to-[#9c27b0] text-white font-medium text-sm px-8 py-3 rounded shadow-md transition-all tracking-wide ${
                      isSubmitting
                        ? "opacity-60 cursor-not-allowed"
                        : "hover:opacity-95 active:scale-98 cursor-pointer"
                    }`}>
                    {isSubmitting ? "Processing..." : "Send Application"}
                  </button>
                </form>
              </div>
            </div>
          )}
        </div>
      </div>
    </>
  );
}
