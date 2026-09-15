
import React, { useEffect } from "react";
import { useLocation, useNavigate } from "react-router-dom";
import { useTranslation } from "react-i18next";
import { Helmet } from "react-helmet-async";
import { usePostDetailData } from "../../store/usePostDetailData";
import { getDriveImageUrl } from "../../constants/getDriveImageUrl";
import Loading from "../Loading";
import { IoMdArrowRoundBack } from "react-icons/io";

const PostDetail = () => {
  const location = useLocation();
  const navigate = useNavigate();
  const { i18n } = useTranslation();

  const id = location.state?.postId;
  const { postDetails, isLoading, error, actions } = usePostDetailData();

  useEffect(() => {
    if (id) {
      actions.fetchPostDetailData(i18n.language, id);
    }
  }, [id, i18n.language, actions]);

  if (!id) {
    return (
      <div className="text-center py-20 font-sans px-4">
        <Helmet>
          <title>Post Not Found | MM Invest</title>
        </Helmet>
        <p className="text-purple mb-4">No active post context found.</p>
        <button
          onClick={() => navigate(-1)}
          className="text-purple font-medium hover:underline">
          ← Go Back
        </button>
      </div>
    );
  }

  if (isLoading) return <Loading />;

  if (error) {
    return (
      <div className="text-center py-20 font-sans px-4">
        <Helmet>
          <title>Error | MM Invest</title>
        </Helmet>
        <p className="text-red-500 font-medium mb-4">Error: {error}</p>
        <button
          onClick={() => navigate(-1)}
          className="text-purple font-medium hover:underline">
          ← Back
        </button>
      </div>
    );
  }

  if (!postDetails) {
    return (
      <div className="text-center py-20 font-sans">
        <Helmet>
          <title>Post Not Found | MM Invest</title>
        </Helmet>
        <p className="text-gray-500 mb-4">Post not found.</p>
        <button
          onClick={() => navigate(-1)}
          className="text-purple font-medium hover:underline">
          ← Go Back
        </button>
      </div>
    );
  }

  // --- PREPARE DYNAMIC SEO VALUES ---
  const seoTitle = `${postDetails.title} | MM Invest`;

  // Extract first text snippet for description fallback if short_description isn't explicit
  const firstParagraph = postDetails.contentBlocks?.find(
    (b) => b.type === "paragraph",
  )?.text;
  const seoDescription =
    postDetails.short_description ||
    firstParagraph?.slice(0, 160) ||
    "Read the latest post and updates from MM Invest.";

  const mainImageUrl = postDetails.img ? getDriveImageUrl(postDetails.img) : "";
  const currentUrl = window.location.href;

  return (
    <div className="w-full cusContainer mx-auto px-4 py-12 font-sans animate-fadeIn">
      {/* Dynamic SEO Meta Injection */}
      <Helmet>
        {/* Standard SEO */}
        <title>{seoTitle}</title>
        <meta name="description" content={seoDescription} />
        {postDetails.category && (
          <meta
            name="keywords"
            content={`${postDetails.category}, MM Invest, news, post`}
          />
        )}

        {/* Open Graph / Facebook / Social Cards */}
        <meta property="og:type" content="article" />
        <meta property="og:title" content={postDetails.title} />
        <meta property="og:description" content={seoDescription} />
        {mainImageUrl && <meta property="og:image" content={mainImageUrl} />}
        <meta property="og:url" content={currentUrl} />

        {/* Twitter Cards */}
        <meta name="twitter:card" content="summary_large_image" />
        <meta name="twitter:title" content={postDetails.title} />
        <meta name="twitter:description" content={seoDescription} />
        {mainImageUrl && <meta name="twitter:image" content={mainImageUrl} />}
      </Helmet>

      {/* Return Navigation Trigger */}
      <button
        className="mb-8 flex items-center gap-8 justify-between bg-gradient-to-t from-purple-200 to-purple-300 text-white font-medium px-10 py-4 hover:opacity-95 active:scale-98 transition-all cursor-pointer"
        onClick={() => navigate(-1)}>
        <IoMdArrowRoundBack className="text-2xl -ml-2" />
        <p>Back</p>
      </button>

      {/* 1. Main Base Banner Graphic Image (Top) */}
      {postDetails.img && (
        <div className="rounded-sm overflow-hidden mb-6 bg-gray-100 shadow-sm">
          <img
            src={mainImageUrl}
            alt="MMI new post details image"
            className="w-full h-full"
          />
        </div>
      )}

      {/* 2. Main Heading Text Title */}
      <h1 className="text-2xl md:text-[32px] font-bold text-[#232536] mb-4 leading-tight tracking-tight">
        {postDetails.title}
      </h1>

      {/* 3. Date/Reading Meta Subtext */}
      {postDetails.meta && (
        <div className="text-xs md:text-sm text-gray-400 font-medium mb-6 tracking-wide">
          {postDetails.meta}
        </div>
      )}

      {/* 4. Dynamic Content Streams (Paragraphs & Lists) */}
      <div className="space-y-6 text-gray-500 text-[15px] md:text-[16px] leading-relaxed tracking-normal">
        {postDetails.contentBlocks.map((block, idx) => {
          // Render Paragraphs
          if (block.type === "paragraph") {
            return (
              <div key={idx} className="space-y-4">
                {block.img && (
                  <div className="w-full my-4 rounded-sm overflow-hidden bg-gray-50 aspect-[3/1] min-h-[180px]">
                    <img
                      src={getDriveImageUrl(block.img)}
                      alt="MMI post details image"
                      className="w-full h-full object-contain"
                    />
                  </div>
                )}
                <p className="whitespace-pre-line">{block.text}</p>
              </div>
            );
          }

          // Render Grouped Multi-row lists
          if (block.type === "listGroup") {
            return (
              <ul
                key={idx}
                className="list-disc pl-5 space-y-2 font-bold text-[#232536] py-3 text-[15px] md:text-[16px]">
                {block.items.map((item, bulletIdx) => (
                  <li key={bulletIdx} className="pl-2">
                    {item}
                  </li>
                ))}
              </ul>
            );
          }

          return null;
        })}
      </div>
    </div>
  );
};

export default PostDetail;
