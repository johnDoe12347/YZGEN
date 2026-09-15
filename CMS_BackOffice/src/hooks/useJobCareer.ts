import { useQuery, useMutation, useQueryClient } from "@tanstack/react-query";
import { jobCareerService } from "../services/jobcareer.service";
import Swal from "sweetalert2";

const JOBCAREERS_KEY = ["jobCareers"];
const JOBPOSITION_KEY =["jobPositions"];
const JOBsTATUS_KEY =["jobStatus"];
const JOBTYPES_KEY =["jobTypes"];

  export const useGetJobCareersQuery = (page: number = 1, q: string = "") => {
    return useQuery({
      queryKey: ["jobCareers", page, q],
      queryFn: async () => {
        const response = await jobCareerService.getJobCareer(page, q);
        return response.data;
      },
    });
  };

export const useGetAllJobCareersQuery = () => {
  return useQuery({
    queryKey: JOBCAREERS_KEY,
    queryFn: jobCareerService.getAllJobCareer,
  });
};

export const useGetJobPosition = () => {
  return useQuery({
    queryKey: JOBPOSITION_KEY,
    queryFn: jobCareerService.getJobPosition,
  });
};

export const useGetJobStatus = () => {
  return useQuery({
    queryKey: JOBsTATUS_KEY,
    queryFn: jobCareerService.getJobStatus,
  });
};

export const useGetJobTypes = () => {
  return useQuery({
    queryKey: JOBTYPES_KEY,
    queryFn: jobCareerService.getJobTypes,
  });
};

export const useCreateJobCareerMutation = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: async (payload: any) => {
      return await jobCareerService.createJobCareer(payload);
    },
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: JOBCAREERS_KEY });
      Swal.fire({
        icon: "success",
        title: "Created Successfully!",
        text: "New job career vacancy has been created successfully.",
        timer: 2000,
        showConfirmButton: false,
      });
    },
    onError: (err: any) => {
      const errorMessage = err?.response?.data?.message ||
        err?.data?.message ||
        err?.message || "Failed to create job career";
      Swal.fire({
        icon: "error",
        title: "Creation Failed",
        text: errorMessage,
        confirmButtonColor: "#2563eb",
      });
    },
  });
};

export const useUpdateJobCareerMutation = () => {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: async ({ id, data }: { id: number; data: FormData }) => {
      return await jobCareerService.updateJobCareer({ id, data });
    },
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: JOBCAREERS_KEY });
      Swal.fire({
        icon: "success",
        title: "Updated Successfully!",
        text: "Job career has been updated successfully.",
        timer: 2000,
        showConfirmButton: false,
      });
    },
    onError: (err: any) => {
      const errorMessage =
        err?.response?.data?.message ||
        err?.data?.message ||
        err?.message ||
        "Failed to update job career";
      Swal.fire({
        icon: "error",
        title: "Update Failed",
        text: errorMessage,
        confirmButtonColor: "#2563eb",
      });
    },
  });
};


export const useDeleteJobCareerMutation = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: jobCareerService.deleteJobCareer,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: JOBCAREERS_KEY });
      Swal.fire({
        icon: "success",
        title: "Deleted!",
        text: "Job career deleted successfully!",
        timer: 2000,
        showConfirmButton: false,
      });
    },
    onError: (err: any) => {
      const errorMessage =
        err?.response?.data?.message ||
        err?.data?.message ||
        err?.message ||
        "Failed to delete job career";
      Swal.fire({
        icon: "error",
        title: "Delete Failed",
        text: errorMessage,
        confirmButtonColor: "#2563eb",
      });
    },
  });
};