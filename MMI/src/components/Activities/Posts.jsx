import React, { useRef, useState } from "react";
import { getDriveImageUrl } from "../../constants/getDriveImageUrl";
import { useNavigate } from "react-router-dom";

export default function Posts({ postsData = [] }) {
  const postsTopRef = useRef(null);
  const navigate = useNavigate();

  const allPostsData = postsData.map((post) => {
    let mediaType = "none";
    let mediaUrl = "";

    if (post.Video && post.Video.trim() !== "") {
      mediaType = "video";
      mediaUrl = post.Video;
    } else if (post.Img && post.Img.trim() !== "") {
      mediaType = "image";
      mediaUrl = post.Img;
    }

    return {
      // CORRECT: This safely maps to "post_01", matching your Zustand filter lookup!
      id: post.PostKey,
      category: post.Title,
      title: post.Text || "Untitled Post",
      description: post.Description || "",
      media: {
        type: mediaType,
        url: mediaUrl,
        alt: post.Title || "Post Media Asset",
      },
    };
  });

  const [currentPage, setCurrentPage] = useState(1);
  const postsPerPage = 5;
  const indexOfLastPost = currentPage * postsPerPage;
  const indexOfFirstPost = indexOfLastPost - postsPerPage;

  const currentPosts = allPostsData.slice(indexOfFirstPost, indexOfLastPost);
  const totalPages = Math.ceil(allPostsData.length / postsPerPage) || 1;

  const handlePrevPage = () => {
    if (currentPage > 1) {
      setCurrentPage((prev) => prev - 1);
      postsTopRef.current?.scrollIntoView({
        behavior: "smooth",
        block: "start",
      });
    }
  };

  const handleNextPage = () => {
    if (currentPage < totalPages) {
      setCurrentPage((prev) => prev + 1);
      postsTopRef.current?.scrollIntoView({
        behavior: "smooth",
        block: "start",
      });
    }
  };

  if (!postsData || postsData.length === 0) {
    return (
      <div className="text-center py-12 text-gray-400">No posts available.</div>
    );
  }

  return (
    <div
      ref={postsTopRef}
      className="w-full cusContainer mx-auto px-4 py-12 font-sans scroll-mt-40">
      <h2 className="text-4xl font-bold text-[#232536] mb-12 tracking-tight">
        All posts
      </h2>

      <div className="space-y-16 mb-16">
        {currentPosts.map((post, index) => (
          <div
            key={index}
            className="flex flex-col md:flex-row gap-8 items-stretch group animate-fadeIn">
            {/* Left Column: Media Thumbnail Container */}
            <div className="w-full md:w-[42%] aspect-[16/10] bg-gray-100 overflow-hidden shrink-0 shadow-sm rounded-sm self-start">
              {post.media.type === "video" ? (
                <iframe
                  className="w-full h-full object-cover"
                  src={post.media.url}
                  title={post.title}
                  frameBorder="0"
                  allow="accelerometer; autoplay; clipboard-write; encrypted-media; gyroscope; picture-in-picture"
                  allowFullScreen></iframe>
              ) : post.media.type === "image" ? (
                <img
                  className="w-full h-full object-cover transition-transform duration-500 group-hover:scale-102"
                  src={post.media.url ? getDriveImageUrl(post.media.url) : ""}
                  alt={post.media.alt}
                />
              ) : (
                <div className="w-full h-full flex items-center justify-center text-gray-400 text-sm">
                  No Media Asset
                </div>
              )}
            </div>

            {/* Right Column: Text Content Info Blocks */}
            <div className="w-full md:w-[58%] pt-2 flex flex-col justify-between">
              <div>
                <h3 className="text-2xl font-bold text-[#232536] mb-2 leading-snug tracking-tight group-hover:text-purple transition-colors duration-200">
                  {post.title}
                </h3>
                <span className="text-sm font-semibold text-gray-400  block py-2">
                  {post.category}
                </span>
                {/* line-clamp-4 prevents multi-row text from completely destroying card layout balance */}
                <p className="text-gray-500 leading-relaxed text-[15px] line-clamp-4 overflow-hidden">
                  {post.description}
                </p>
              </div>

              {/* Fixed Bottom Button Alignment Container */}
              <div className="w-full flex justify-start mt-6">
                <button
                  onClick={() =>
                    navigate(`/activity/detail`, { state: { postId: post.id } })
                  }
                  className="bg-gradient-to-b from-purple-300 to-purple-200 hover:from-[#ab47bc] hover:to-[#8e24aa] text-white font-bold px-6 py-2.5 transition-all duration-200 shadow-sm ease-in-out cursor-pointer active:scale-[0.98] text-sm">
                  Read More
                </button>
              </div>
            </div>
          </div>
        ))}
      </div>

      {/* Pagination Controls */}
      {totalPages > 1 && (
        <div className="flex justify-center items-center gap-6 text-lg font-medium pt-6 border-t border-gray-100 select-none">
          <button
            onClick={handlePrevPage}
            disabled={currentPage === 1}
            className={`transition-colors duration-200 font-medium cursor-pointer ${
              currentPage === 1
                ? "text-gray-300 cursor-not-allowed"
                : "text-gray-500 hover:text-[#232536]"
            }`}>
            &lt; Prev
          </button>
          <span className="text-sm text-gray-400 font-normal">
            Page {currentPage} of {totalPages}
          </span>
          <button
            onClick={handleNextPage}
            disabled={currentPage === totalPages}
            className={`transition-colors duration-200 font-bold cursor-pointer ${
              currentPage === totalPages
                ? "text-gray-300 cursor-not-allowed"
                : "text-[#232536] hover:text-purple"
            }`}>
            Next &gt;
          </button>
        </div>
      )}
    </div>
  );
}
