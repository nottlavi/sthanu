import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { getUserLogs, uploadCert } from "../api/donation.api";

export function useUserDonations() {
  return useQuery({
    queryKey: ["userDonationLogs"],
    queryFn: getUserLogs,
    staleTime: 1000 * 60 * 5,
  });
}

export function useUploadCertificate() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (file: File) => uploadCert(file),
    onSettled: () => {
      queryClient.invalidateQueries({ queryKey: ["userDonationLogs"] });

      console.log("hello there");

      queryClient.invalidateQueries({ queryKey: ["currentUser"] });
    },
  });
}
