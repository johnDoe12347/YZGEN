import { useQuery } from "@tanstack/react-query";
import { userRoleService } from "../services/userrole.service";

export const useGetRBACMenuQuery = (userId: number) => {
  return useQuery({
    queryKey: ["rbacMenu", userId],
    queryFn: async () => {
      const res = await userRoleService.getRBAC(userId);
      return res.data;
    },
    enabled: !!userId,
  });
};