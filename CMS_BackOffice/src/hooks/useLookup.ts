import { useQuery } from "@tanstack/react-query";
import { lookupService } from "../services/lookup.service";

export const useGetMenuItemStatusQuery = () =>
  useQuery({
    queryKey: ["menu-item-status"],
    queryFn: lookupService.getMenuItemStatus,
  });

export const useGetPageStatusQuery = () =>
  useQuery({
    queryKey: ["page-status"],
    queryFn: lookupService.getPageStatus,
  });

export const useGetBannerStatusQuery = () =>
  useQuery({
    queryKey: ["banner-status"],
    queryFn: lookupService.getBannerStatus,
  });

export const useGetPostStatusQuery = () =>
  useQuery({
    queryKey: ["post-status"],
    queryFn: lookupService.getPostStatus,
  });

export const useGetCommentStatusQuery = () =>
  useQuery({
    queryKey: ["comment-status"],
    queryFn: lookupService.getCommentStatus,
  });

export const useGetInquiryStatusQuery = () =>
  useQuery({
    queryKey: ["inquire-status"],
    queryFn: lookupService.getInquiryStatus,
  });

export const useGetMenuStatusQuery = () =>
  useQuery({
    queryKey: ["menu-status"],
    queryFn: lookupService.getMenuStatus,
  });


export const useGetJobApplicantStatusQuery = () =>
  useQuery({
    queryKey: ["job-applicant-status"],
    queryFn: lookupService.getJobApplicantStatus,
  });

export const useGetFormSubmissionStatusQuery = () =>
  useQuery({
    queryKey: ["form-submission-status"],
    queryFn: lookupService.getFormSubmissionStatus,
  });

export const useGetFormFieldTypeQuery = () =>
  useQuery({
    queryKey: ["form-field-type"],
    queryFn: lookupService.getFormFieldType,
  });

export const useGetMenuRouteQuery = () =>
  useQuery({
    queryKey: ["menu-route"],
    queryFn: lookupService.getMenuRoute,
  });

export const useTemplateNoQuery = () =>
  useQuery({
    queryKey: ["template-no"],
    queryFn: async () => {
      const res = await lookupService.getTemplate();

      return (res || []).map((item: any) => ({
        label: item.name ?? item.value ?? item,
        value: item.name ?? item.value ?? item,
      }));
    },
  });