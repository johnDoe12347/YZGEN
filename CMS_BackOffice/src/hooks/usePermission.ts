import {
  useMutation,
  useQuery,
  useQueryClient,
} from "@tanstack/react-query";

import { permissionService } from "../services/permission.service";

export const useGetPermissionsQuery = (page: number) => {
  return useQuery({
    queryKey: ["permissions", page],
    queryFn: () => permissionService.getAll(page),
  });
};

export const useGetAllPermissionsQuery = () =>
  useQuery({
    queryKey: ["permissions"],
    queryFn: permissionService.getAllPermisson,
  });

export const useCreatePermissionMutation = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: permissionService.create,
    onSuccess: () => {
      queryClient.invalidateQueries({
        queryKey: ["permissions"],
      });
    },
  });
};

export const useUpdatePermissionMutation = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: permissionService.update,
    onSuccess: () => {
      queryClient.invalidateQueries({
        queryKey: ["permissions"],
      });
    },
  });
};

export const useDeletePermissionMutation = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: permissionService.delete,
    onSuccess: () => {
      queryClient.invalidateQueries({
        queryKey: ["permissions"],
      });
    },
  });
};