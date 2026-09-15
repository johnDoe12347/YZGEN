// import React, { useState } from "react";
// import { useParams, useNavigate, useLocation } from "react-router-dom";
// import { useCreateComment } from "../../../Hooks/useComment";
// import { fadeIn, fadeInFL, scaleUp } from "../../../animation";
// import { motion } from "framer-motion";
// import ImageCard from "../../shares/ImageCard";
// import { p } from "framer-motion/client";

// // Hardcoded fallback data to prevent crashes if a user directly reloads or bookmarks the URL
// const MOCK_ANNOUNCEMENTS = [
//   {
//     id: 53,
//     title: "<h3><strong>How To Start Using MOB4</strong></h3>",
//     content:
//       "<p>There are many variations of passages of Lorem Ipsum available...</p>",
//     featured_desktop_image_left:
//       "https://tst-cms-api.samuraigiant.com/storage/app/public/pages/featured_desktop_images_left/ClVUXczW2pvUFDTAgyTU5vCnIgc6RPvNvtI4BQ7k.png",
//     expiry: "02/01/2027",
//     category: { name: "Breaking News" },
//     created_at: "2026-07-02T03:44:47.000000Z",
//   },
// ];

// const AnnouncementDetail = () => {
//   const { id } = useParams();
//   const navigate = useNavigate();
//   const location = useLocation();
//   const {
//     mutate,
//     isPending,
//     isSuccess,
//     isError,
//     error,
//     data: responseData,
//   } = useCreateComment();

//   const [formData, setFormData] = useState({
//     guest_name: "",
//     guest_email: "",
//     content: "",
//   });

//   // Helper utility function to clean up structural HTML wrappers safely
//   const stripHtml = (htmlString) => {
//     if (!htmlString) return "";
//     return htmlString.replace(/<\/?[^>]+(>|$)/g, "");
//   };

//   const rawDetail =
//     location.state || MOCK_ANNOUNCEMENTS.find((a) => a.id === Number(id));

//   // Safe fallback guard if item doesn't exist anywhere
//   if (!rawDetail) {
//     return (
//       <div className="text-center py-24">
//         <h3 className="text-xl font-bold text-slate-800">Page Not Found</h3>
//         <button
//           onClick={() => navigate(-1)}
//           className="mt-4 text-sm text-[#72091c] font-bold underline cursor-pointer">
//           Return to previous page
//         </button>
//       </div>
//     );
//   }

//   const short_description = stripHtml(rawDetail.short_description);
//   const content = rawDetail.content || "";
//   const image =
//     rawDetail.featured_desktop_image ||
//     rawDetail.featured_desktop_image_left ||
//     "/news/announcement.png";
//   const title = rawDetail.title || "Management";
//   const is_enable_comment = rawDetail.is_enable_comment;

//   // Format Date string cleanly
//   const formattedDate = rawDetail.created_at
//     ? new Date(rawDetail.created_at).toLocaleDateString("en-US", {
//         month: "short",
//         day: "numeric",
//         year: "numeric",
//       })
//     : "July 5, 2026";

//   const handleSelectAnnouncement = (announcementId) => {
//     navigate(`/announcement-detail/${announcementId}`);
//     window.scrollTo({ top: 0, behavior: "smooth" });
//   };

//   // --- 2. Change & Submit Event Handlers Added ---
//   const handleInputChange = (e) => {
//     const { name, value } = e.target;
//     setFormData((prev) => ({ ...prev, [name]: value }));
//   };

//   const handleSubmitComment = (e) => {
//     e.preventDefault();

//     const payload = {
//       post_id: Number(id),
//       guest_name: formData.guest_name,
//       guest_email: formData.guest_email,
//       content: formData.content,
//       status: "commented",
//     };

//     mutate(payload, {
//       onSuccess: () => {
//         // Clear out input fields upon successful submission
//         setFormData({ guest_name: "", guest_email: "", content: "" });
//       },
//     });
//   };

//   return (
//     <div className="w-full bg-nude">
//       {/* SECTION 1: Top Hero & Main Header Info (Matches top section of image) */}
//       <div className="cusContainer mx-auto pb-8">
//         <div className="bg-nude ">
//           <motion.div
//             variants={fadeIn(0.1)}
//             initial="hidden"
//             whileInView="show"
//             viewport={{ once: true }}
//             className="flex flex-col md:flex-row items-center lg:justify-center xl:justify-between gap-10 xl:gap-16">
//             {/* Left Column: Text Content */}
//             <div className="w-full flex flex-col justify-start overflow-y-auto max-h-[60vh]  [&::-webkit-scrollbar]:hidden [-ms-overflow-style:none] [scrollbar-width:none]">
//               <button
//                 onClick={() => navigate(-1)}
//                 className="pt-10 cursor-pointer font-bold text-dark-red hover:text-slate-700 transition flex items-center gap-1">
//                 ← Back to previous page
//               </button>

//               {title && (
//                 <motion.p
//                   variants={fadeInFL(0.1)}
//                   initial="hidden"
//                   whileInView="show"
//                   viewport={{ once: true }}
//                   className="text-3xl font-black py-4 leading-tight text-gray-900"
//                   dangerouslySetInnerHTML={{ __html: title }}
//                 />
//               )}

//               <div className="flex gap-2 pt-2 pb-4">
//                 <span
//                   className="border border-gray-300 px-2.5 py-0.5 rounded text-gray-600 font-semibold tracking-wider"
//                   dangerouslySetInnerHTML={{ __html: "Category" }}
//                 />
//                 <span
//                   className="border border-gray-300 px-2.5 py-0.5 rounded text-gray-600 font-semibold tracking-wider"
//                   dangerouslySetInnerHTML={{
//                     __html: rawDetail.category?.name || "Post",
//                   }}
//                 />
//               </div>

//               <div className="tracking-wide text-gray-700">{formattedDate}</div>

//               {content && (
//                 <motion.div
//                   variants={fadeInFL(0.3)}
//                   initial="hidden"
//                   whileInView="show"
//                   viewport={{ once: true }}
//                   className="font-medium text-sm sm:text-base lg:text-lg text-gray-800 leading-relaxed mt-2"
//                   dangerouslySetInnerHTML={{ __html: content }}
//                 />
//               )}
//             </div>

//             {/* Right Column: Display Image */}
//             <div className="w-full py-10 flex  xl:justify-end">
//               <ImageCard
//                 Img={image}
//                 className="lg:w-[500px] lg:h-[500px]  object-cover"
//               />
//             </div>
//           </motion.div>
//         </div>

//         {/* Large Clean Title Header
//         <h1
//           className="text-xl md:text-2xl text-slate-900 font-bold leading-snug"
//           dangerouslySetInnerHTML={{ __html: short_description }}></h1> */}
//       </div>

//       {/* SECTION 2: Content & Form Blocks (Matches bottom warm section of image) */}
//       <div className="w-full bg-nude py-8 ">
//         <div className="max-w-[1100px] mx-auto px-4 md:px-8">
//           {/* Comment Form Wrapper Container */}
//           {is_enable_comment == 1 && (
//             <div className=" max-w-3xl mx-auto">
//               <div className="text-center mb-8">
//                 <h3 className="text-2xl font-bold text-slate-800 tracking-tight">
//                   Write a comment
//                 </h3>
//                 <p className="text-sm text-slate-500 mt-1.5 font-medium">
//                   Leave a comment about your experience.
//                 </p>
//               </div>

//               {/* --- 3. Form action hooked and status feedback blocks embedded smoothly --- */}
//               <form onSubmit={handleSubmitComment} className="space-y-4">
//                 <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
//                   <input
//                     type="text"
//                     name="guest_name"
//                     value={formData.guest_name}
//                     onChange={handleInputChange}
//                     required
//                     placeholder="Your Name"
//                     className="w-full border border-gray-200 rounded-sm px-4 py-3 text-sm focus:outline-none focus:border-red-800 bg-white shadow-sm"
//                   />
//                   <input
//                     type="email"
//                     name="guest_email"
//                     value={formData.guest_email}
//                     onChange={handleInputChange}
//                     required
//                     placeholder="Your Email"
//                     className="w-full border border-gray-200 rounded-sm px-4 py-3 text-sm focus:outline-none focus:border-red-800 bg-white shadow-sm"
//                   />
//                 </div>
//                 <input
//                   type="text"
//                   placeholder="Subject"
//                   className="w-full border border-gray-200 rounded-sm px-4 py-3 text-sm focus:outline-none focus:border-red-800 bg-white shadow-sm"
//                   hidden
//                 />
//                 <textarea
//                   rows="5"
//                   name="content"
//                   value={formData.content}
//                   onChange={handleInputChange}
//                   required
//                   placeholder="Your Message"
//                   className="w-full border border-gray-200 rounded-sm px-4 py-3 text-sm focus:outline-none focus:border-red-800 bg-white shadow-sm resize-none"></textarea>

//                 {/* Inline Status Message Displays */}
//                 {isSuccess && (
//                   <div className="text-center text-sm font-semibold p-2 rounded-sm bg-green-50 text-green-700 border border-green-200">
//                     {responseData?.message || "Comment created successfully!"}
//                   </div>
//                 )}

//                 {isError && (
//                   <div className="text-center text-sm font-semibold p-2 rounded-sm bg-red-50 text-red-700 border border-red-200">
//                     {error?.response?.data?.message ||
//                       "Something went wrong. Please try again."}
//                   </div>
//                 )}

//                 <div className="text-center pt-2">
//                   <button
//                     type="submit"
//                     disabled={isPending}
//                     className="bg-dark-red cursor-pointer hover:bg-white border hover:border-dark-red hover:text-dark-red disabled:bg-gray-400 text-white text-sm font-bold tracking-widest px-10 py-2 transition shadow-md rounded-3xl lg:text-base">
//                     {isPending ? "Submitting..." : "Submit"}
//                   </button>
//                 </div>
//               </form>
//             </div>
//           )}
//         </div>
//       </div>
//     </div>
//   );
// };

// export default AnnouncementDetail;

import React, { useState } from "react";
import { useParams, useNavigate, useLocation } from "react-router-dom";
import { useCreateComment } from "../../../Hooks/useComment";
import { fadeIn, fadeInFL, fadeUp, scaleUp } from "../../../animation";
import ImageCard from "../../shares/ImageCard";
import { p } from "framer-motion/client";
import HeaderText from "../../shares/HeaderText";
import BodyText from "../../../shares/BodyText";
import { motion } from "framer-motion";
import { cn } from "../../../utils";
import { useTranslation } from "react-i18next";
import { usePostDetail } from "../../../Hooks/usePostDetail";

// Hardcoded fallback data to prevent crashes if a user directly reloads or bookmarks the URL
const MOCK_ANNOUNCEMENTS = [
  {
    id: 53,
    title: "<h3><strong>How To Start Using MOB4</strong></h3>",
    content:
      "<p>There are many variations of passages of Lorem Ipsum available...</p>",
    featured_desktop_image_left:
      "https://tst-cms-api.samuraigiant.com/storage/app/public/pages/featured_desktop_images_left/ClVUXczW2pvUFDTAgyTU5vCnIgc6RPvNvtI4BQ7k.png",
    expiry: "02/01/2027",
    category: { name: "Breaking News" },
    created_at: "2026-07-02T03:44:47.000000Z",
  },
];

const AnnouncementDetail = () => {
  const { id } = useParams();
  const navigate = useNavigate();
  const location = useLocation();
  const {
    mutate,
    isPending,
    isSuccess,
    isError,
    error,
    data: responseData,
  } = useCreateComment();

  // Fetch API data reactive to current language
  const { data: apiResponse } = usePostDetail(id);

  const [formData, setFormData] = useState({
    guest_name: "",
    guest_email: "",
    content: "",
  });

  // Helper utility function to clean up structural HTML wrappers safely
  const stripHtml = (htmlString) => {
    if (!htmlString) return "";
    return htmlString.replace(/<\/?[^>]+(>|$)/g, "");
  };

  // Bind API data first for language updates, fallback to router state/mock
  const rawDetail =
    apiResponse?.data ||
    location.state ||
    MOCK_ANNOUNCEMENTS.find((a) => a.id === Number(id));
  // console.log(rawDetail, "post detail data");

  // Safe fallback guard if item doesn't exist anywhere
  if (!rawDetail) {
    return (
      <div className="text-center py-24 px-4">
        <h3 className="text-xl font-bold text-slate-800">Page Not Found</h3>
        <button
          onClick={() => navigate(-1)}
          className="mt-4 text-sm text-[#72091c] font-bold underline cursor-pointer">
          Return to previous page
        </button>
      </div>
    );
  }

  const short_description = stripHtml(rawDetail.short_description);
  const content = rawDetail.content || "";
  const image =
    rawDetail.featured_desktop_image ||
    rawDetail.featured_desktop_image_left ||
    "/defaultImg.jpg";
  const title = rawDetail.title || "Management";
  const is_enable_comment = rawDetail.is_enable_comment;

  // Format Date string cleanly
  const formattedDate = rawDetail.created_at
    ? new Date(rawDetail.created_at).toLocaleDateString("en-US", {
        month: "short",
        day: "numeric",
        year: "numeric",
      })
    : "";

  const handleSelectAnnouncement = (announcementId) => {
    navigate(`/announcement-detail/${announcementId}`);
    window.scrollTo({ top: 0, behavior: "smooth" });
  };

  // Change & Submit Event Handlers
  const handleInputChange = (e) => {
    const { name, value } = e.target;
    setFormData((prev) => ({ ...prev, [name]: value }));
  };

  const handleSubmitComment = (e) => {
    e.preventDefault();

    const payload = {
      post_id: Number(id),
      guest_name: formData.guest_name,
      guest_email: formData.guest_email,
      content: formData.content,
      status: "commented",
    };

    mutate(payload, {
      onSuccess: () => {
        // Clear out input fields upon successful submission
        setFormData({ guest_name: "", guest_email: "", content: "" });
      },
    });
  };

  return (
    <div className="w-full bg-nude lg:pt-10 pt-4">
      {/* SECTION 1: Top Hero & Main Header Info */}
      <div className="cusContainer mx-auto px-4 sm:px-6 lg:px-0 pb-8">
        <div className="bg-nude">
          <motion.div
            variants={fadeIn(0.1)}
            initial="hidden"
            whileInView="show"
            viewport={{ once: true }}
            className="flex flex-col lg:flex-row items-center lg:items-start justify-between gap-8 lg:gap-12 xl:gap-16">
            {/* Left Column: Text Content */}
            <div className="w-full lg:w-1/2 flex flex-col justify-start lg:max-h-[75vh]  pr-0 lg:pr-2">
              <button
                onClick={() => navigate(-1)}
                className="pt-6 sm:pt-10 cursor-pointer font-bold text-dark-red hover:text-slate-700 transition flex items-center gap-1 text-sm sm:text-base">
                ← Back to previous page
              </button>

              {/* <HeaderText text={title} className="uppercase " /> */}
              <motion.p
                variants={fadeUp(0.5)}
                initial="hidden"
                whileInView="show"
                className={cn(
                  "text-3xl xl:text-4xl font-medium py-2 lg:py-4",
                  "leading-13",
                  "text-dark-red [&_*]:!text-dark-red",
                )}
                dangerouslySetInnerHTML={{ __html: title }}>
                {/* {title} */}
              </motion.p>

              <div className="flex flex-wrap gap-2 pt-1 pb-3">
                {/* <span
                  className="border border-gray-300 px-2.5 py-0.5 rounded text-xs sm:text-sm text-gray-600 font-semibold tracking-wider"
                  dangerouslySetInnerHTML={{ __html: "Category" }}
                /> */}
                <span
                  className="border border-gray-300 px-2.5 py-0.5 rounded text-xs sm:text-sm  font-semibold tracking-wider text-gray-600 [&_*]:!text-gray-600"
                  dangerouslySetInnerHTML={{
                    __html: rawDetail.category?.name || "Post",
                  }}
                />
              </div>

              <div className="tracking-wide text-xs sm:text-sm text-gray-700 font-medium pb-2">
                {formattedDate}
              </div>
              <BodyText
                text={content}
                className="xl:h-[350px]  lg:h-[300px] h-auto overflow-y-auto [&::-webkit-scrollbar]:w-1 [&::-webkit-scrollbar-track]:bg-transparent [&::-webkit-scrollbar-thumb]:bg-gray-400/0 hover:[&::-webkit-scrollbar-thumb]:bg-gray-400/50 [&::-webkit-scrollbar-thumb]:rounded-full"
              />
              {/* {content && (
                <motion.div
                  variants={fadeInFL(0.3)}
                  initial="hidden"
                  whileInView="show"
                  viewport={{ once: true }}
                  className="font-medium text-sm sm:text-base lg:text-lg text-gray-800 leading-relaxed mt-2 break-words"
                  dangerouslySetInnerHTML={{ __html: content }}
                />
              )} */}
            </div>

            {/* Right Column: Display Image */}
            <div className="w-full lg:w-1/2 py-4 lg:py-10 flex justify-center lg:justify-end">
              <ImageCard Img={image} className="w-full h-full" />
            </div>
          </motion.div>
        </div>
      </div>

      {/* SECTION 2: Content & Form Blocks */}
      <div className="w-full bg-nude py-6 sm:py-8">
        <div className="max-w-[1100px] mx-auto px-4 sm:px-6 md:px-8">
          {/* Comment Form Wrapper Container */}
          {is_enable_comment == 1 && (
            <div className="max-w-3xl mx-auto">
              <div className="text-center mb-6 sm:mb-8">
                <h3 className="text-xl sm:text-2xl font-bold text-slate-800 tracking-tight">
                  Write a comment
                </h3>
                <p className="text-xs sm:text-sm text-slate-500 mt-1.5 font-medium">
                  Leave a comment about your experience.
                </p>
              </div>

              {/* Form Action & Feedback */}
              <form onSubmit={handleSubmitComment} className="space-y-4">
                <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                  <input
                    type="text"
                    name="guest_name"
                    value={formData.guest_name}
                    onChange={handleInputChange}
                    required
                    placeholder="Your Name"
                    className="w-full border border-gray-200 rounded-3xl px-4 py-3 text-sm focus:outline-none focus:border-red-800 bg-white shadow-sm"
                  />
                  <input
                    type="email"
                    name="guest_email"
                    value={formData.guest_email}
                    onChange={handleInputChange}
                    required
                    placeholder="Your Email"
                    className="w-full border border-gray-200 rounded-3xl px-4 py-3 text-sm focus:outline-none focus:border-red-800 bg-white shadow-sm"
                  />
                </div>
                <input
                  type="text"
                  placeholder="Subject"
                  className="w-full border border-gray-200 rounded-3xl px-4 py-3 text-sm focus:outline-none focus:border-red-800 bg-white shadow-sm"
                  hidden
                />
                <textarea
                  rows="5"
                  name="content"
                  value={formData.content}
                  onChange={handleInputChange}
                  required
                  placeholder="Your Message"
                  className="w-full border border-gray-200 rounded-3xl px-4 py-3 text-sm focus:outline-none focus:border-red-800 bg-white shadow-sm resize-none"></textarea>

                {/* Status Displays */}
                {isSuccess && (
                  <div className="text-center text-xs sm:text-sm font-semibold p-2.5 rounded-sm bg-green-50 text-green-700 border border-green-200">
                    {responseData?.message || "Comment created successfully!"}
                  </div>
                )}

                {isError && (
                  <div className="text-center text-xs sm:text-sm font-semibold p-2.5 rounded-sm bg-red-50 text-red-700 border border-red-200">
                    {error?.response?.data?.message ||
                      "Something went wrong. Please try again."}
                  </div>
                )}

                <div className="text-center pt-2">
                  <button
                    type="submit"
                    disabled={isPending}
                    className="bg-dark-red cursor-pointer hover:bg-white border hover:border-dark-red hover:text-dark-red disabled:bg-gray-400 text-white text-xs sm:text-sm font-bold tracking-widest px-8 sm:px-10 py-2.5 transition shadow-md rounded-3xl lg:text-base">
                    {isPending ? "Submitting..." : "Submit"}
                  </button>
                </div>
              </form>
            </div>
          )}
        </div>
      </div>
    </div>
  );
};

export default AnnouncementDetail;
