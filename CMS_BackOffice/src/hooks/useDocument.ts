import { useQuery, useMutation, useQueryClient } from "@tanstack/react-query";
import { documentService } from "../services/document.service";
import { fileService } from "../services/file.service";
import Swal from "sweetalert2";

const DOCUMENT_KEY = ["documents"];
const DOCUMENT_STATUS_KEY = ["document-statuses"];

export const useGetDocumentsQuery = (page: number = 1, q: string = "") => {
  return useQuery({
    queryKey: ["documents", page, q],
    queryFn: async () => {
      const response = await documentService.getDocuments(page, q);
      return response.data;
    },
  });
};

/* ---------------- GET ALL ---------------- */
export const useGetAllDocumentsQuery = () => {
  return useQuery({
    queryKey: DOCUMENT_KEY,
    queryFn: documentService.getAllDocuments,
  });
};

/* ---------------- STATUS ---------------- */
export const useGetDocumentStatus = () => {
  return useQuery({
    queryKey: DOCUMENT_STATUS_KEY,
    queryFn: documentService.getDocumentStatus,
  });
};

/* ---------------- CREATE ---------------- */
export const useCreateDocumentMutation = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (formData: FormData) =>
      documentService.createDocument(formData),

    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: DOCUMENT_KEY });

      Swal.fire("Success", "Document created successfully", "success");
    },

    onError: (err: any) => {
      Swal.fire("Error", err?.message || "Create failed", "error");
    },
  });
};

/* ---------------- UPDATE ---------------- */
export const useUpdateDocumentMutation = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ id, formData }: { id: number; formData: FormData }) =>
      documentService.updateDocument(id, formData),

    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: DOCUMENT_KEY });

      Swal.fire("Success", "Document updated successfully", "success");
    },

    onError: (err: any) => {
      Swal.fire("Error", err?.message || "Update failed", "error");
    },
  });
};

/* ---------------- DELETE ---------------- */
export const useDeleteDocumentMutation = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: documentService.deleteDocument,

    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: DOCUMENT_KEY });

      Swal.fire("Deleted", "Document removed", "success");
    },

    onError: (err: any) => {
      Swal.fire("Error", err?.message || "Delete failed", "error");
    },
  });
};

//Image Delete
export const useRemoveFileMutation = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: fileService.remove,

    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["document"] });

      // IMPORTANT: also refetch immediately
      queryClient.refetchQueries({ queryKey: ["document"] });
    },
  });
};