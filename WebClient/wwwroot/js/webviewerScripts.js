window.webviewerFunctions = {

    initWebViewer: function (pdfUrl,dotNetHelper) {
        const viewerElement = document.getElementById('viewer');
        const domElements = {};
        const elementWidth = 100;
        const elementHeight = 25;
        var appendItemList1 = [] ;

        WebViewer({
            path: 'lib',
            initialDoc: pdfUrl,
            licenseKey: '8CRU385kYXOZbTJYh3kV',
        }, viewerElement).then((instance) => {
            // now you can access APIs through the WebViewer instance
            const { Core, UI } = instance;
            const { documentViewer } = instance.Core;


            Core.documentViewer.on('pageComplete', pageNumber => {
                if (domElements[pageNumber]) {
                    const zoom = documentViewer.getZoomLevel();
                    //const zoom = 100;
                    const pageContainer = document.getElementById('pageContainer' + pageNumber);
                    // add back and scale elements for the rerendered page
                    domElements[pageNumber].forEach(elementData => {
                        elementData.element.style.left = elementData.left * zoom;
                        elementData.element.style.top = elementData.top * zoom;
                        elementData.element.style.width = elementWidth * zoom;
                        elementData.element.style.height = elementHeight * zoom;
                        pageContainer.appendChild(elementData.element);
                    });
                }
            });

            // adding an event listener for when a document is loaded
            Core.documentViewer.addEventListener('documentLoaded', () => {
                const doc = documentViewer.getDocument();
                const x = 0;
                const y = 0;
                const pageNumber = 1;
                const pdfCoords = doc.getPDFCoordinates(pageNumber, x, y);


                // convert back to viewer coordinates
                const viewerCoords = doc.getViewerCoordinates(pageNumber, pdfCoords.x, pdfCoords.y);
                UI.setZoomLevel('100%');
                //Core.documentViewer.setFitMode(Core.documentViewer.FitMode.FitWidth);
            });

            // adding an event listener for when the page number has changed
            Core.documentViewer.addEventListener('pageNumberUpdated', (pageNumber) => {


            });

            documentViewer.on('click', e => {
                var btnCoordinators = document.querySelectorAll(".GetCoordinatorSign");
                var button = document.querySelectorAll('[data-number]')
                var keyNumber = -1;
                var btnSign = null;
                btnCoordinators.forEach(function (btn) {
                    var number = btn.getAttribute('data-number');
                    var allowSign = btn.getAttribute('data-sign');

                    if (btn.id === ("GetCoordinatorSign_" + number) && allowSign === 'true') {
                        btnSign = btn;
                        keyNumber = parseInt(number);
                        //query object

                        var elementRemove = appendItemList1.filter(function (el) {
                            return el.key == keyNumber;
                        });

                        if (elementRemove.length > 0) {
                            documentViewer.QI.querySelector('#' + elementRemove[0].id).remove();
                            //remove object from array object
                            appendItemList1 = appendItemList1.filter(function (el) {
                                return el.key != keyNumber;
                            });
                        }
                    } 
                });

                if (btnSign != null) {
                    // Lấy tọa độ chuột liên quan đến cửa sổ
                    const windowCoordinates = getMouseLocation(e);

                    // Lấy chế độ hiển thị hiện tại của trình xem tài liệu
                    const displayMode = documentViewer.getDisplayModeManager().getDisplayMode();

                    // Xác định trang được click dựa trên tọa độ chuột
                    const page = displayMode.getSelectedPages(windowCoordinates, windowCoordinates);
                    const clickedPage = (page.first !== null) ? page.first : documentViewer.getCurrentPage() - 1;

                    // Chuyển đổi tọa độ từ cửa sổ sang tọa độ trang
                    const pageCoordinates = displayMode.windowToPage(windowCoordinates, clickedPage);

                    // Lấy mức độ phóng to hiện tại của trình xem tài liệu
                    const zoom = documentViewer.getZoomLevel();

                    // Tạo phần tử div tùy chỉnh cho chữ ký
                    const customElement = document.createElement('div');
                    customElement.style.position = 'absolute';
                    customElement.style.left = pageCoordinates.x * zoom + "px";
                    customElement.style.top = pageCoordinates.y * zoom + "px";
                    customElement.style.color = 'red';
                    customElement.style.width = '200px';   // Đặt chiều rộng là 200px
                    customElement.style.height = '40px';   // Đặt chiều cao là 40px
                    customElement.style.zIndex = 35;
                    customElement.style.backgroundColor = '#e0e4e7'; // Đặt màu nền là màu xám
                    customElement.style.color = '#00AB9D';
                    customElement.innerHTML = 'CHỮ KÝ ' + keyNumber;
                    customElement.style.display = 'flex';   // Sử dụng flexbox để căn giữa theo chiều dọc và ngang
                    customElement.style.alignItems = 'center';  // Căn giữa theo chiều dọc
                    customElement.style.justifyContent = 'center';  // Căn giữa theo chiều ngang
                    customElement.id = "div_" + Date.now();

                    // Thêm phần tử chữ ký vào container của trang
                    const pageContainer = documentViewer.QI.querySelector('#pageContainer' + clickedPage);
                    pageContainer.appendChild(customElement);

                    // Lưu chi tiết chữ ký vào mảng hoặc danh sách
                    appendItemList1.push({ key: keyNumber, id: customElement.id });

                    // Cập nhật trạng thái và giao diện của nút
                    btnSign?.setAttribute('data-sign', 'false');
                    btnSign.style.backgroundColor = "var(--rz-primary)";

                    // Log tọa độ và số thứ tự chữ ký
                    const defaultA4HeightInPixel = 842; // Chiều cao mặc định của trang A4 PDF (pixel)
                    const newYCoordinateInPixel = defaultA4HeightInPixel - pageCoordinates.y * zoom;


                    // Gọi phương thức .NET bất đồng bộ với tọa độ chữ ký
                    dotNetHelper.invokeMethodAsync('SetCoordinator', pageCoordinates.pageNumber, pageCoordinates.x, newYCoordinateInPixel, parseInt(keyNumber));
                }

            });

            const getMouseLocation = e => {
                const scrollElement = documentViewer.getScrollViewElement();

                const scrollLeft = scrollElement.scrollLeft || 0;
                const scrollTop = scrollElement.scrollTop || 0;

                return {
                    x: e.pageX + scrollLeft,
                    y: e.pageY + scrollTop
                };
            };

            // adds a button to the header that on click sets the page to the next page
            // UI.setHeaderItems(header => {
            //     header.push({
            //         type: 'actionButton',
            //         img: 'https://icons.getbootstrap.com/assets/icons/caret-right-fill.svg',
            //         onClick: () => {
            //             const currentPage = Core.documentViewer.getCurrentPage();
            //             const totalPages = Core.documentViewer.getPageCount();
            //             const atLastPage = currentPage === totalPages;

            //             if (atLastPage) {
            //                 Core.documentViewer.setCurrentPage(1);
            //             } else {
            //                 Core.documentViewer.setCurrentPage(currentPage + 1);
            //             }
            //         }
            //     });
            // });
        })
    },

    allowSign: function (number) {

        var btnCoordinators = document.querySelectorAll(".GetCoordinatorSign");

        btnCoordinators.forEach(function (btn) {
            if (btn.id === ("GetCoordinatorSign_" + number)) {
                btn?.setAttribute('data-sign', 'true')
                btn.style.backgroundColor = "red";
            } else {
                btn?.setAttribute('data-sign', 'false')
                btn.style.backgroundColor = "var(--rz-primary)";
            }
        });
    },
};
