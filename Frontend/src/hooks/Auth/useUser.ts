import api from "@/Utils/Api/apiRequest";
import IsAdminUser from "@/Utils/IsAdminUser";
import type { UserType } from "@/types/User/user.types";
import { useQuery } from "@tanstack/react-query";

export default function useUser() {
  const query = useQuery<UserType>({
    queryKey: ["user"],
    queryFn: () => api.get<UserType>("auth/me"),
    staleTime: 1000 * 60 * 10,
    retry: false,
  });

  return { ...query, isAdmin: IsAdminUser(query.data) };
}
