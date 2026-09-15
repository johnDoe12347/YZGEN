@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row">
            @include('layouts.left-menu')

            <div class="col mt-3">
                @include('session-messages')

                <!-- Header -->
                <div class="d-flex justify-content-between align-items-center my-2 pb-3">
                    <h3 class="mb-0">Teacher Fee Payments</h3>
                    <a href="{{ route('teacherfeespayment.create') }}" class="btn btn-outline-primary py-1 btn">
                        <i class="fas fa-plus me-1"></i> @lang('localizationkeys.AddNewPayment')
                    </a>
                </div>

                <!-- Payment Table -->
                <div class="mb-2 mt-2 bg-white-10 p-4 " style="border-radius: 10px">
                    <div class="table-responsive border rounded" style="max-height: 500px; overflow-y: auto;">
                        <table class="table table-hover mb-0">
                            <thead class="table-light" style="position: sticky; top: 0; z-index: 1;">
                                <tr>
                                    <th width="50">#</th>
                                    <th>@lang('localizationkeys.Teacher')</th>
                                    <th>@lang('localizationkeys.Month')</th>
                                    <th>@lang('localizationkeys.Amount') (MMK)</th>
                                    <th>@lang('localizationkeys.PaymentDate')</th>
                                    <th>@lang('localizationkeys.Status')</th>
                                    <th>@lang('localizationkeys.Method')</th>
                                    <th>@lang('localizationkeys.Remarks')</th>
                                    <th width="160">@lang('localizationkeys.Actions')</th>
                                </tr>
                            </thead>
                            <tbody>
                                @forelse($payments as $index => $payment)
                                    <tr>
                                        <td>{{ $index + 1 }}</td>
                                        <td>{{ $payment->teacher->first_name ?? 'N/A' }}</td>
                                        <td>{{ \Carbon\Carbon::parse($payment->payment_for)->format('F Y') }}</td>
                                        <td class="fw-bold">{{ number_format($payment->amount) }}</td>
                                        <td>{{ \Carbon\Carbon::parse($payment->payment_date)->format('Y-m-d') }}</td>
                                        <td>
                                            <span
                                                class="badge 
                                                                                                                                                        @if($payment->fees_status === 'paid') bg-success
                                                                                                                                                        @elseif($payment->fees_status === 'unpaid') bg-warning text-dark
                                                                                                                                                        @else bg-secondary
                                                                                                                                                        @endif">
                                                {{ ucfirst($payment->fees_status) }}
                                            </span>
                                        </td>
                                        <td>
                                            <span class="badge bg-light text-dark">{{ $payment->payment_method ?? '-' }}</span>
                                        </td>
                                        <td>{{ $payment->remarks ?? '-' }}</td>
                                        <td>
                                            <div class="d-flex gap-1">
                                                <a href="{{ route('teacherfeespayment.edit', $payment->id) }}"
                                                    class="btn btn-sm btn-outline-primary" title="Edit">
                                                    @lang('localizationkeys.Edit')
                                                </a>
                                                <form action="{{ route('teacherfeespayment.destroy', $payment->id) }}"
                                                    method="POST" class="d-inline" onsubmit="return confirm('Are you sure?')">
                                                    @csrf
                                                    @method('DELETE')
                                                    <button class="btn btn-sm btn-outline-danger" title="Delete">
                                                        @lang('localizationkeys.Delete')
                                                    </button>
                                                </form>
                                            </div>
                                        </td>
                                    </tr>
                                @empty
                                    <tr>
                                        <td colspan="9" class="text-center">@lang('localizationkeys.NoDataFound')</td>
                                    </tr>
                                @endforelse
                            </tbody>
                        </table>
                        @if($payments->total() > 0)
                            {{ $payments->links() }}
                        @endif

                    </div>
                    <div class="text-end mt-2 me-2">
                        <strong>@lang('localizationkeys.TotalAmount'): </strong>
                        <span class="text-success fw-bold">{{ number_format($totalAmount) }}
                            @lang('localizationkeys.MMK')</span>
                    </div>
                </div>
            </div>
        </div>
    </div>
@endsection