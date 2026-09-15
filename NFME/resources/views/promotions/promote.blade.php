@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row justify-content-start">
            @include('layouts.left-menu')
            <div class="col-lg-10">
                <div class="row pt-2">
                    <div class="col ps-4">
                        <p class="display-6 mb-3 mt-2 fw-bold" style="font-size: 20px">
                            @lang('localizationkeys.PromotionLevels')
                        </p>
                           {{-- AJAX Success Message Placeholder --}}
                            <div id="ajaxSuccessMessage"></div>
                        <div class="card">
                            <div class="card-body table-responsive">
                                <form id="promotionForm" method="POST">
                                    @csrf

                                    <label for="new_level" class="fw-bold mb-0">@lang('localizationkeys.SelectLevelToPromote')</label>
                                    <div class="row mb-3 mt-2">
                                        <div class="col-3">
                                            <select name="new_level" id="new_level" class="form-select">
                                                @if($students->isNotEmpty())
                                                    @php
                                                        $currentLevel = $students->first()->level;
                                                    @endphp
                                                    @if($currentLevel == 'Level-1')
                                                        <option value="Level-2">Level-2</option>
                                                    @elseif($currentLevel == 'Level-2')
                                                        <option value="Level-3">Level-3</option>
                                                    @elseif($currentLevel == 'Level-3')
                                                        <option value="Level-3">Level-3</option>
                                                    @endif
                                                @endif
                                            </select>
                                        </div>

                                        <div class="d-flex justify-content-end align-items-center col-9">
                                            <button type="submit" class="btn btn-primary" id="actionButton">
                                                @if($currentLevel == 'Level-3')
                                                    @lang('localizationkeys.GenerateCertificates')
                                                @else
                                                    @lang('localizationkeys.PromoteSelected')
                                                @endif
                                            </button>
                                        </div>
                                    </div>

                                    <table class="table table-bordered">
                                        <thead style="background-color: #dbeafe; text-align: center">
                                            <tr>
                                                <th><input type="checkbox" id="selectAllCheckBox"></th>
                                                <th>@lang('localizationkeys.No')</th>
                                                <th>@lang('localizationkeys.Name')</th>
                                                <th>@lang('localizationkeys.Level')</th>
                                                <th>@lang('localizationkeys.Gender')</th>
                                                <th>@lang('localizationkeys.Actions')</th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                            @forelse($students as $index => $student)
                                                <tr>
                                                    <td class="text-center">
                                                        <input type="checkbox" name="student_ids[]" value="{{ $student->id }}"
                                                            class="row-checkbox">
                                                    </td>
                                                    <td>
                                                        {{ \App\Helpers\NumberHelper::formatByLocale(($students->currentPage() - 1) * $students->perPage() + $loop->iteration) }}
                                                    </td>
                                                    <td>{{ $student->student_name }}</td>
                                                    <td>{{ $student->level }}</td>
                                                    <td>{{ $student->gender }}</td>
                                                    <td>
                                                        <a href="{{ route('student.profile', $student->id) }}"
                                                            class="btn btn-sm btn-outline-success">@lang('localizationkeys.Profile')</a>
                                                        <a href="{{ route('promotions.previewCertificates', $student->id) }}"
                                                            class="btn btn-sm btn-outline-success">@lang('localizationkeys.Preview')</a>
                                                    </td>
                                                </tr>
                                            @empty
                                                <tr>
                                                    <td colspan="8" class="text-center">@lang('localizationkeys.NoStudentsFound')</td>
                                                </tr>
                                            @endforelse
                                        </tbody>
                                    </table>
                                </form>
                            </div>
                            {{-- Pagination --}}
                            <div class="d-flex justify-content-between align-items-center ms-3">
                                <p class="fw-bold">
                                    @lang('localizationkeys.Total') {{ $students->total() }}
                                    @lang('localizationkeys.StudentTotal')
                                </p>
                                {{ $students->links() }}
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    {{-- Promotion Confirmation Modal --}}
    <div class="modal fade" id="promotionConfirmModal" tabindex="-1" aria-hidden="true">
        <div class="modal-dialog modal-dialog-centered">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title">@lang('localizationkeys.Confirmation')</h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
                </div>
                <div class="modal-body">
                    @lang('localizationkeys.ConfirmPromotion')
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">
                        @lang('localizationkeys.ConfirmNo')
                    </button>
                    <button type="button" class="btn btn-primary" id="confirmPromotionBtn">
                        @lang('localizationkeys.ConfirmYes')
                    </button>
                </div>
            </div>
        </div>
    </div>

    <div class="modal fade" id="generateCertificateConfirmModal" tabindex="-1" aria-hidden="true">
        <div class="modal-dialog modal-dialog-centered">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title">@lang('localizationkeys.Confirmation')</h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
                </div>
                <div class="modal-body">
                    @lang('localizationkeys.ConfirmCertificateGeneration')
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">
                        @lang('localizationkeys.ConfirmNo')
                    </button>
                    <button type="button" class="btn btn-primary" id="confirmGenerateCertificateBtn">
                    <span id="btnText">@lang('localizationkeys.ConfirmYes')</span>
                    <span id="btnLoading" class="d-none">
                        <span class="spinner-border spinner-border-sm"></span> Processing...
                    </span>
                </button>
                </div>
            </div>
        </div>
    </div>

    <script>
        document.addEventListener('DOMContentLoaded', function () {
        const form = document.getElementById('promotionForm');
        const selectAll = document.getElementById('selectAllCheckBox');
        const checkboxes = document.querySelectorAll('.row-checkbox');
        const newLevel = document.getElementById('new_level');
        const actionButton = document.getElementById('actionButton');

        // Select All
        selectAll.addEventListener('click', function () {
            const allChecked = [...checkboxes].every(cb => cb.checked);
            checkboxes.forEach(cb => cb.checked = !allChecked);
            selectAll.checked = !allChecked;
        });

        // Intercept submit
        form.addEventListener('submit', function (e) {
        e.preventDefault();

        const selectedStudents = [...checkboxes].filter(cb => cb.checked);
        if (selectedStudents.length === 0) {
            alert('@lang("localizationkeys.SelectAtLeastOneStudent")');
            return;
        }

        let actionUrl;
        let modalId;

        if (newLevel.value === 'Level-3') {
            // Generate Certificates
            actionUrl = "{{ route('promotions.generateCertificates') }}";
            modalId = 'generateCertificateConfirmModal';
        } else {
            // Bulk Promote
            actionUrl = "{{ route('promotions.bulkPromote') }}";
            modalId = 'promotionConfirmModal';
        }

        form.action = actionUrl;

        // Show correct modal
        const modal = new bootstrap.Modal(document.getElementById(modalId));
        modal.show();
    });

        // Promotion confirm
        document.getElementById('confirmPromotionBtn').addEventListener('click', function () {
            form.submit();
        });

        // Certificate confirm
        document.getElementById('confirmGenerateCertificateBtn').addEventListener('click', function () {
        const button = this;
        const btnText = document.getElementById('btnText');
        const btnLoading = document.getElementById('btnLoading');

        const selectedStudents = [...document.querySelectorAll('.row-checkbox:checked')]
            .map(cb => cb.value);

        if (selectedStudents.length === 0) {
            alert('@lang("localizationkeys.SelectAtLeastOneStudent")');
            return;
        }

        // SHOW LOADING
        button.disabled = true;
        btnText.classList.add('d-none');
        btnLoading.classList.remove('d-none');

        fetch("{{ route('promotions.generateCertificates') }}", {
            method: "POST",
            headers: {
                "Content-Type": "application/json",
                "X-CSRF-TOKEN": "{{ csrf_token() }}"
            },
            body: JSON.stringify({ student_ids: selectedStudents })
        })
        .then(res => res.json())
        .then(data => {

            const modal = bootstrap.Modal.getInstance(document.getElementById('generateCertificateConfirmModal'));
            modal.hide();

            if (!data.success) {
                alert(data.message);
                return;
            }

            // Download files
            data.files.forEach((file, index) => {
                setTimeout(() => {
                    let link = document.createElement('a');
                    link.href = '/storage/' + file;
                    link.download = '';
                    document.body.appendChild(link);
                    link.click();
                    document.body.removeChild(link);
                }, index * 400);
            });

            // Show Bootstrap alert instead of alert()
            const alertDiv = document.getElementById('ajaxSuccessMessage');
            alertDiv.innerHTML = `
                <div class="alert alert-success alert-dismissible fade show mt-3" role="alert">
                    ${data.message}
                    <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
                </div>
            `;
        })
        .catch(() => {
            alert('Error generating certificates');
        })
        .finally(() => {
            // RESET BUTTON
            button.disabled = false;
            btnText.classList.remove('d-none');
            btnLoading.classList.add('d-none');
        });
    });
    });
    </script>
@endsection