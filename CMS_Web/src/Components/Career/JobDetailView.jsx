import React, { useState, useEffect } from "react";
import { useLocation, useNavigate, useParams } from "react-router-dom";
import { FaArrowLeft, FaShareAlt } from "react-icons/fa";
import { useSubmitApplication } from "../../Hooks/useSubmitApplication";
import { useJobDetail } from "../../Hooks/useJobDetail"; // Import your new hook
import { FaArrowRight } from "react-icons/fa6";
import Loading from "../../Loading";
import Label from "../shares/Label";
import Swal from "sweetalert2";

export default function JobDetailView() {
  const { id } = useParams();
  const location = useLocation();
  const navigate = useNavigate();

  const routerJobData = location.state?.selectedJob;
  const { data: serverJobData, isLoading, isError } = useJobDetail(id, "en");
  //   console.log(serverJobData.data.job_description);
  const selectedJob = serverJobData?.data;
  // console.log(selectedJob, "select jobs");

  const { mutate: submitApp, isPending: isSubmitting } = useSubmitApplication();

  const [cvFile, setCvFile] = useState(null);
  const [projectFile, setProjectFile] = useState(null);
  const [otherFile, setOtherFile] = useState(null);
  const [formFields, setFormFields] = useState({
    applicant_name: "",
    applicant_email: "",
    contact_phone: "",
    cover_letter: "",
  });

  useEffect(() => {
    window.scrollTo({ top: 0, behavior: "smooth" });
  }, [selectedJob]);

  // Handle Loading States cleanly
  if (isLoading && !routerJobData) {
    return <Loading />;
  }

  // Handle Missing Data or Network Errors
  if (isError || !selectedJob) {
    return (
      <div className="text-center py-20 bg-[#FDFBF7] min-h-screen flex flex-col items-center justify-center">
        <p className="text-sm md:text-base text-gray-500 mb-4">
          Could not retrieve job specifications.
        </p>
        <button
          onClick={() => navigate("/")}
          className="text-sm md:text-base font-bold text-blue-600 underline">
          Return to Openings List
        </button>
      </div>
    );
  }

  const handleInputChange = (e) => {
    setFormFields({ ...formFields, [e.target.name]: e.target.value });
  };

  const handleFormSubmit = async (e) => {
    e.preventDefault();

    if (!cvFile) {
      Swal.fire({
        icon: "warning",
        title: "CV Required",
        text: "Please upload your CV Profile.",
        confirmButtonColor: "#7A0616",
      });
      return;
    }

    const result = await Swal.fire({
      title: "Submit Application?",
      text: "Are you sure you want to submit this job application?",
      icon: "question",
      showCancelButton: true,
      confirmButtonText: "Yes, Submit",
      cancelButtonText: "Cancel",
      confirmButtonColor: "#7A0616",
      cancelButtonColor: "#6B7280",
    });

    if (!result.isConfirmed) return;

    const formData = new FormData();

    formData.append("applicant_name", formFields.applicant_name);
    formData.append("applicant_email", formFields.applicant_email);
    formData.append("contact_phone", formFields.contact_phone);
    formData.append(
      "subject",
      `Application for ${selectedJob.job_title || selectedJob.job_position}`,
    );
    formData.append("cover_letter", formFields.cover_letter);
    formData.append("job_career_id", String(selectedJob.id));
    formData.append("status", "received");
    formData.append("internal_notes", "Submitted via Careers Portal");

    formData.append("attached_file_cv_url", cvFile);

    if (projectFile) {
      formData.append("attached_file_project_url", projectFile);
    }

    if (otherFile) {
      formData.append("attached_file_other_url", otherFile);
    }

    submitApp(formData, {
      onSuccess: async () => {
        await Swal.fire({
          icon: "success",
          title: "Application Submitted!",
          text: "Your application has been sent successfully.",
          confirmButtonColor: "#7A0616",
        });

        setFormFields({
          applicant_name: "",
          applicant_email: "",
          contact_phone: "",
          cover_letter: "",
        });

        setCvFile(null);
        setProjectFile(null);
        setOtherFile(null);

        navigate("/");
      },

      onError: (error) => {
        Swal.fire({
          icon: "error",
          title: "Submission Failed",
          text:
            error?.response?.data?.message ||
            error?.message ||
            "Something went wrong while submitting your application.",
          confirmButtonColor: "#7A0616",
        });
      },
    });
  };

  return (
    <div className="min-h-screen bg-nude py-10 px-4 md:px-8 lg:px-20 text-gray-800">
      <div className="cusContainer mx-auto space-y-8">
        <button
          onClick={() => navigate(-1)}
          className="flex items-center gap-2 text-sm lg:text-lg  font-semibold text-dark-red cursor-pointer hover:text-gray-900 transition-colors mb-4">
          <FaArrowLeft /> Back to previous
        </button>

        {/* Header Block Banner */}
        <div className="bg-white border border-gray-100 rounded-xl p-6 shadow-sm flex flex-col sm:flex-row justify-between items-start sm:items-center gap-4">
          <div className="flex gap-4 items-center">
            <img
              src="/jobIcon.svg"
              alt=""
              className="w-10 h-10 object-contain rounded-md"
            />
            <div>
              <h2 className="text-xl font-bold text-gray-900">
                {selectedJob.job_title || selectedJob.job_position}
              </h2>
              <p className="text-sm text-gray-400 font-medium mt-0.5">
                Banking •{" "}
                {selectedJob.branch?.city?.name ||
                  selectedJob.branch?.name ||
                  "Yangon"}{" "}
                • {selectedJob.job_type || "Full Time"}
              </p>
            </div>
          </div>
          <div className="flex items-center gap-3 w-full sm:w-auto">
            {/* <button className="p-2.5 border border-gray-200 rounded-md hover:bg-gray-50 text-gray-500 transition-colors">
              <FaShareAlt className="w-4 h-4" />
            </button> */}
            <a
              href="#apply-form"
              className="bg-dark-red hover:bg-red-100 text-white font-semibold text-sm py-2.5 px-6 rounded-3xl transition-colors text-center flex-grow sm:flex-grow-0">
              Apply
            </a>
          </div>
        </div>

        {/* Grid Split Content Matrix */}
        <div className="grid grid-cols-1 bg-white rounded-2xl border border-gray-200 lg:grid-cols-3 gap-8">
          <div className="lg:col-span-2  p-6 md:p-8 space-y-6 ">
            {selectedJob && (
              <div>
                <h2 className=" lg:text-lg font-bold text-gray-900 mb-2">
                  Description
                </h2>
                <p
                  className="text-sm md:text-base  text-gray-500 leading-relaxed"
                  dangerouslySetInnerHTML={{
                    __html: selectedJob.job_description,
                  }}></p>
              </div>
            )}

            {selectedJob.job_requirement && (
              <div className="prose prose-sm max-w-none text-gray-600 space-y-2 HTMLContainer">
                <h2 className=" font-bold text-gray-900 mb-2 texxt-sm md:text-lg">
                  Requirements & Details
                </h2>
                <div
                  className="text-sm md:text-base"
                  dangerouslySetInnerHTML={{
                    __html: selectedJob.job_requirement,
                  }}
                />
              </div>
            )}
          </div>

          <div className="space-y-6">
            <div className=" p-6 space-y-4 border-b-2 border-gray-400/20">
              <h3 className="text-sm lg:text-lg font-bold text-gray-900">
                About this role
              </h3>
              <div className="space-y-3 text-sm lg:text-base">
                <div className="flex justify-between  pb-2">
                  <span className="text-gray-400 ">Date Posted</span>
                  <span className="font-semibold text-gray-700 text-sm lg:text-base">
                    {selectedJob.valid_from
                      ? selectedJob.valid_from.split(" ")[0]
                      : "Recently"}
                  </span>
                </div>
                <div className="flex justify-between  pb-2">
                  <span className="text-gray-400">Valid Until</span>
                  <span className="font-semibold text-gray-700">
                    {selectedJob.valid_to
                      ? selectedJob.valid_to.split(" ")[0]
                      : "Urgent"}
                  </span>
                </div>
                <div className="flex justify-between  pb-2">
                  <span className="text-gray-400">Job Type</span>
                  <span className="font-semibold text-gray-700">
                    {selectedJob.job_type || "Full Time"}
                  </span>
                </div>
                <div className="flex justify-between">
                  <span className="text-gray-400">Salary Status</span>
                  <span className="font-semibold text-[#B91C1C]">
                    {selectedJob.salary_status
                      ? `${Number(selectedJob.salary_status).toLocaleString()} MMK`
                      : "Negotiable"}
                  </span>
                </div>
              </div>
            </div>

            <div className="  border-b-2 pb-6 border-gray-400/20  ">
              <h3 className=" font-bold p-3  text-gray-900 mb-1 text-sm lg:text-lg">
                Categories
              </h3>
              <span
                className="px-3 font-medium text-sm lg:text-base rounded-md"
                dangerouslySetInnerHTML={{
                  __html: selectedJob.categories,
                }}></span>
            </div>
            <div className=" ">
              <h3 className=" p-3 font-bold text-gray-900 text-sm lg:text-lg mb-1">
                Required Skills
              </h3>
              <span
                className="px-3 font-medium text-sm lg:text-base rounded-md"
                dangerouslySetInnerHTML={{
                  __html: selectedJob.required_skills_en,
                }}></span>
            </div>
          </div>
        </div>

        {/* Perks & Benefits section */}
        {selectedJob.benefits && selectedJob.benefits.length > 0 && (
          <div className="bg-white border border-gray-100 rounded-xl p-6 md:p-8 shadow-sm">
            <h3 className=" font-bold text-gray-900 mb-1 text-sm lg:text-lg">
              Perks & Benefits
            </h3>
            <p className="text-sm text-gray-400 mb-6">
              What you get when joining our banking team
            </p>
            <div className="grid grid-cols-1 sm:grid-cols-2 md:grid-cols-4 gap-6 text-left">
              {selectedJob.benefits.map((benefit) => (
                <div key={benefit.id} className="flex gap-3 items-start">
                  {benefit.icon_path_url && (
                    <img
                      src={benefit.icon_path_url}
                      alt="icon image"
                      className="w-10 h-10 object-contain bg-blue-5/40 p-1.5 rounded-lg flex-shrink-0"
                    />
                  )}
                  <div>
                    <h4 className="text-sm md:text-base font-bold text-gray-800 mb-1">
                      {benefit.title}
                    </h4>
                    <p className="text-sm md:text-sm text-gray-400 leading-normal">
                      {benefit.description}
                    </p>
                  </div>
                </div>
              ))}
            </div>
          </div>
        )}

        {/* Application Form */}
        <div
          id="apply-form"
          className=" rounded-xl p-6 md:p-8  text-start max-w-4xl mx-auto">
          <h3 className="text-2xl font-bold text-slate-900 mb-6">
            Apply For This Role
          </h3>
          <form onSubmit={handleFormSubmit} className="space-y-5 text-left">
            <div>
              <Label labelText="Full Name " />{" "}
              <span className="text-red-500 text-lg font-bold">*</span>
              <input
                required
                type="text"
                name="applicant_name"
                value={formFields.applicant_name}
                onChange={handleInputChange}
                className="w-full text-sm md:text-sm border border-gray-200 rounded-3xl p-3 bg-white focus:outline-none"
                placeholder="Your Full Name"
              />
            </div>
            <div>
              <Label labelText="Email " />
              <span className="text-red-500 text-lg font-bold">*</span>
              <input
                required
                type="email"
                name="applicant_email"
                value={formFields.applicant_email}
                onChange={handleInputChange}
                className="w-full text-sm md:text-sm border border-gray-200 rounded-3xl bg-white p-3 focus:outline-none"
                placeholder="Email Address"
              />
            </div>
            <div>
              <Label labelText="Contact Number " />
              <span className="text-red-500 text-lg font-bold">*</span>
              <input
                required
                type="text"
                name="contact_phone"
                value={formFields.contact_phone}
                onChange={handleInputChange}
                className="w-full text-sm md:text-sm border border-gray-200 bg-white rounded-3xl p-3 focus:outline-none"
                placeholder="Phone Number"
              />
            </div>
            <div>
              <Label labelText="Resume File (CV Profile) " />
              <span className="text-red-500 text-lg font-bold">*</span>
              <input
                required
                type="file"
                accept=".pdf,.doc,.docx"
                onChange={(e) => setCvFile(e.target.files[0])}
                className="w-full text-sm md:text-sm text-gray-500 border border-gray-200 rounded-3xl p-3 bg-white file:mr-4 file:py-1 file:px-3 file:rounded file:border-0 file:text-sm file:font-semibold file:bg-blue-50 file:text-blue-700"
              />
            </div>
            <div>
              <Label labelText="Project Files / Portfolio (Optional) " />
              <input
                type="file"
                accept=".pdf,.doc,.docx,.zip"
                onChange={(e) => setProjectFile(e.target.files[0] || null)}
                className="w-full text-sm md:text-sm text-gray-500 border border-gray-200 rounded-3xl p-3 bg-white file:mr-4 file:py-1 file:px-3 file:rounded file:border-0 file:text-sm file:font-semibold file:bg-blue-50 file:text-blue-700"
              />
            </div>
            <div>
              <Label labelText="Other Supporting Documents (Optional) " />
              <input
                type="file"
                accept=".pdf,.doc,.docx,.zip"
                onChange={(e) => setOtherFile(e.target.files[0] || null)}
                className="w-full text-sm md:text-sm text-gray-500 border border-gray-200 rounded-3xl p-3 bg-white file:mr-4 file:py-1 file:px-3 file:rounded file:border-0 file:text-sm file:font-semibold file:bg-blue-50 file:text-blue-700"
              />
            </div>
            <div>
              <Label labelText="Cover Letter " />
              <span className="text-red-500 text-lg font-bold">*</span>

              <textarea
                required
                name="cover_letter"
                rows="4"
                value={formFields.cover_letter}
                onChange={handleInputChange}
                className="w-full text-sm md:text-sm border border-gray-200 rounded-3xl bg-white p-3 focus:outline-none"
                placeholder="Write your cover letter here..."></textarea>
            </div>
            <div className="pt-2 flex justify-center items-center">
              <button
                type="submit"
                disabled={isSubmitting}
                className="w-fit bg-dark-red px-6 hover:bg-red-800 text-white font-bold text-sm md:text-base py-3.5 rounded-3xl transition-all disabled:bg-gray-400 flex items-center justify-center gap-2">
                {isSubmitting ? "Sending..." : "Send Application"}
                <FaArrowRight />
              </button>
            </div>
          </form>
        </div>
      </div>
    </div>
  );
}
