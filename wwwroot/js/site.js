document.addEventListener('DOMContentLoaded', function() {
    const inputTextarea = document.getElementById('inputTextarea');
    const charCount = document.getElementById('charCount');
    const copyButton = document.getElementById('copyButton');
    const downloadButton = document.getElementById('downloadButton');
    const cleanedTextElement = document.getElementById('cleanedText');

    if (inputTextarea && charCount) {
        function updateCharCount() {
            const count = inputTextarea.value.length;
            charCount.textContent = count.toLocaleString();
        }
        
        inputTextarea.addEventListener('input', updateCharCount);
        updateCharCount();
    }

    if (copyButton && cleanedTextElement) {
        copyButton.addEventListener('click', function() {
            const text = cleanedTextElement.textContent || cleanedTextElement.innerText;
            
            if (navigator.clipboard && navigator.clipboard.writeText) {
                navigator.clipboard.writeText(text).then(function() {
                    const originalHTML = copyButton.innerHTML;
                    copyButton.innerHTML = '<span>✓</span>';
                    copyButton.style.background = 'var(--success)';
                    copyButton.style.borderColor = 'var(--success)';
                    copyButton.style.color = 'white';
                    
                    setTimeout(function() {
                        copyButton.innerHTML = originalHTML;
                        copyButton.style.background = '';
                        copyButton.style.borderColor = '';
                        copyButton.style.color = '';
                    }, 2000);
                }).catch(function(err) {
                    console.error('Failed to copy:', err);
                });
            } else {
                const textArea = document.createElement('textarea');
                textArea.value = text;
                textArea.style.position = 'fixed';
                textArea.style.opacity = '0';
                document.body.appendChild(textArea);
                textArea.select();
                
                try {
                    document.execCommand('copy');
                    const originalHTML = copyButton.innerHTML;
                    copyButton.innerHTML = '<span>✓</span>';
                    copyButton.style.background = 'var(--success)';
                    copyButton.style.borderColor = 'var(--success)';
                    copyButton.style.color = 'white';
                    
                    setTimeout(function() {
                        copyButton.innerHTML = originalHTML;
                        copyButton.style.background = '';
                        copyButton.style.borderColor = '';
                        copyButton.style.color = '';
                    }, 2000);
                } catch (err) {
                    console.error('Failed to copy:', err);
                }
                
                document.body.removeChild(textArea);
            }
        });
    }

    if (downloadButton && cleanedTextElement) {
        downloadButton.addEventListener('click', function() {
            const text = cleanedTextElement.textContent || cleanedTextElement.innerText;
            const blob = new Blob([text], { type: 'text/plain' });
            const url = URL.createObjectURL(blob);
            const a = document.createElement('a');
            a.href = url;
            a.download = 'cleaned-text.txt';
            document.body.appendChild(a);
            a.click();
            document.body.removeChild(a);
            URL.revokeObjectURL(url);
            
            // Visual feedback
            const originalHTML = downloadButton.innerHTML;
            downloadButton.innerHTML = '<span>✓</span>';
            downloadButton.style.background = 'var(--success)';
            downloadButton.style.borderColor = 'var(--success)';
            downloadButton.style.color = 'white';
            
            setTimeout(function() {
                downloadButton.innerHTML = originalHTML;
                downloadButton.style.background = '';
                downloadButton.style.borderColor = '';
                downloadButton.style.color = '';
            }, 1500);
        });
    }

    const tooltipTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="tooltip"]'));
    tooltipTriggerList.map(function(tooltipTriggerEl) {
        return new bootstrap.Tooltip(tooltipTriggerEl);
    });
});
