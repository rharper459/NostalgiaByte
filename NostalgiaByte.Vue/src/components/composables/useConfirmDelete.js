import Swal from 'sweetalert2'

export function useConfirmDelete() {
  async function confirmDelete(recordName, onConfirm, { showSuccess = true } = {}) {
    const result = await Swal.fire({
      title: 'DELETE RECORD?',
      text: `${recordName} will be removed from the archive.`,
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'DELETE',
      cancelButtonText: 'CANCEL',
      background: '#120824',
      color: '#f0f7f2',
      confirmButtonColor: '#ff4757',
      cancelButtonColor: '#26104a',
    })

    if (!result.isConfirmed) return false

    try {
      await onConfirm()
      if (showSuccess) {
        await Swal.fire({
          title: 'RECORD DELETED',
          icon: 'success',
          timer: 1300,
          showConfirmButton: false,
          background: '#120824',
          color: '#f0f7f2',
        })
      }
      return true
    } catch {
      return false
    }
  }

  return { confirmDelete }
}
