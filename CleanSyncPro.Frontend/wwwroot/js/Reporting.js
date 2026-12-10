document.getElementById('exportBtn')?.addEventListener('click', () => {
    Swal.fire({
        icon: 'success',
        title: 'Report exported!',
        showConfirmButton: false,
        timer: 1500
    });
});
