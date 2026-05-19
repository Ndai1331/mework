
window.downloadQRCode  = function(qrCodeImage, userName) {
    const a = document.createElement('a');
    a.href = qrCodeImage; // Đảm bảo qrCodeImage là URL hợp lệ
    a.download = `qr_${userName}.png`;
    a.click();
    a.remove();
}

window.downloadAndTriggerFileInput = async (url, fileName) => {
    const response = await fetch(url);
    const blob = await response.blob();
    const file = new File([blob], fileName, { type: blob.type });

    // Tạo sự kiện để kích hoạt InputFile
    const input = document.querySelector('input.file-input');
    input.files = new DataTransfer().files;
    const dataTransfer = new DataTransfer();
    dataTransfer.items.add(file);
    input.files = dataTransfer.files;

    // Kích hoạt sự kiện change
    const event = new Event('change', { bubbles: true });
    input.dispatchEvent(event);
};